using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Disqord.Bot.Commands.Interaction;
using Qmmands;
using Qommon;

namespace Disqord.Bot.Commands.Components;

public static partial class DefaultComponentExecutionSteps
{
    public class BindValues : CommandExecutionStep
    {
        protected override ValueTask<IResult> OnExecuted(ICommandContext context)
        {
            var componentContext = Guard.IsAssignableToType<IDiscordComponentCommandContext>(context);
            Guard.IsNotNull(context.Command);

            var command = Guard.IsAssignableToType<ComponentCommand>(context.Command);
            var interaction = componentContext.Interaction;
            var parameterOffset = context.RawArguments?.Count ?? 0; // TODO: RawArguments is a dictionary, so this is wrong.
            if (interaction is ISelectionComponentInteraction selectionInteraction)
            {
                var parameter = command.Parameters.ElementAtOrDefault(parameterOffset);
                if (parameter != null && !PopulateSelectionComponentEntityArguments(componentContext, parameter, selectionInteraction.SelectedValues, selectionInteraction.ComponentType))
                {
                    context.SetRawArgument(parameter, ToMultiString(selectionInteraction.SelectedValues));
                }
            }
            else if (interaction is IModalSubmitInteraction modalSubmitInteraction)
            {
                var parameters = command.Parameters;
                var parameterCount = parameters.Count;
                var modalComponents = GetInteractableComponents(modalSubmitInteraction.Components);

                if (command.BindModalArgumentsByCustomId)
                {
                    BindModalArgumentsByCustomId(componentContext, command.Name, parameters, parameterOffset, parameterCount, modalComponents);
                }
                else
                {
                    BindModalArgumentsPositionally(componentContext, parameters, parameterOffset, parameterCount, modalComponents);
                }
            }

            return Next.ExecuteAsync(context);
        }

        protected virtual void BindModalArgumentsPositionally(IDiscordComponentCommandContext context, IReadOnlyList<IParameter> parameters, int parameterOffset, int parameterCount, IEnumerable<IModalComponent> modalComponents)
        {
            using var modalComponentsEnumerator = modalComponents.GetEnumerator();
            for (var parameterIndex = parameterOffset; parameterIndex < parameterCount && modalComponentsEnumerator.MoveNext(); parameterIndex++)
            {
                var parameter = parameters[parameterIndex];
                BindArgumentFromModalComponent(context, parameter, modalComponentsEnumerator.Current);
            }
        }

        protected virtual void BindModalArgumentsByCustomId(IDiscordComponentCommandContext context, string commandName, IReadOnlyList<IParameter> parameters, int parameterOffset, int parameterCount, IEnumerable<IModalComponent> modalComponents)
        {
            var modalComponentsByCustomId = new Dictionary<string, IModalComponent>();
            foreach (var modalComponent in modalComponents)
            {
                modalComponentsByCustomId[((ICustomIdentifiableEntity) modalComponent).CustomId] = modalComponent;
            }

            for (var parameterIndex = parameterOffset; parameterIndex < parameterCount; parameterIndex++)
            {
                var parameter = parameters[parameterIndex];
                if (!modalComponentsByCustomId.TryGetValue(parameter.Name, out var modalComponent))
                {
                    Throw.InvalidOperationException($"The modal submission is missing a component with the custom ID '{parameter.Name}' required to bind parameter '{parameter.Name}' of command '{commandName}'.");
                }

                BindArgumentFromModalComponent(context, parameter, modalComponent);
            }
        }

        protected virtual IEnumerable<IModalComponent> GetInteractableComponents(IEnumerable<IModalComponent> modalComponents)
        {
            foreach (var modalComponent in modalComponents)
            {
                if (modalComponent is ICustomIdentifiableEntity)
                {
                    yield return modalComponent;

                    continue;
                }

                var innerModalComponents = ExtractInnerModalComponents(modalComponent);
                foreach (var innerInteractableComponent in GetInteractableComponents(innerModalComponents))
                {
                    yield return innerInteractableComponent;
                }
            }
        }

        protected virtual IEnumerable<IModalComponent> ExtractInnerModalComponents(IModalComponent modalComponent)
        {
            if (modalComponent is IModalRowComponent rowComponent)
            {
                foreach (var innerComponent in rowComponent.Components)
                {
                    yield return innerComponent;
                }
            }
            else if (modalComponent is IModalLabelComponent labelComponent)
            {
                yield return labelComponent.Component;
            }
        }

        protected virtual void BindArgumentFromModalComponent(IDiscordComponentCommandContext context, IParameter parameter, IModalComponent modalComponent)
        {
            if (modalComponent is IModalSelectionComponent selectionComponent && PopulateSelectionComponentEntityArguments(context, parameter, selectionComponent.Values, selectionComponent.Type))
            {
                return;
            }

            if (modalComponent is IModalFileUploadComponent fileUploadComponent)
            {
                var typeInformation = parameter.GetTypeInformation();
                if (typeof(IAttachment).IsAssignableFrom(typeInformation.ActualType))
                {
                    var entityInteraction = Guard.IsAssignableToType<IEntityInteraction>(context.Interaction);
                    var attachmentIds = fileUploadComponent.AttachmentIds;
                    if (!typeInformation.IsEnumerable)
                    {
                        if (attachmentIds.Count == 0)
                        {
                            if (!typeInformation.IsOptional)
                            {
                                Throw.InvalidOperationException($"No file was uploaded for the required parameter '{parameter.Name}'.");
                            }
                        }
                        else if (attachmentIds.Count > 1)
                        {
                            Throw.InvalidOperationException($"Multiple files were uploaded for the parameter '{parameter.Name}', which only accepts a single file.");
                        }
                        else
                        {
                            context.SetArgument(parameter, entityInteraction.Entities.Attachments[attachmentIds[0]]);
                        }
                    }
                    else
                    {
                        var attachments = new IAttachment[attachmentIds.Count];
                        for (var i = 0; i < attachmentIds.Count; i++)
                        {
                            attachments[i] = entityInteraction.Entities.Attachments[attachmentIds[i]];
                        }

                        context.SetArgument(parameter, attachments);
                    }

                    return;
                }
            }

            var rawArgument = GetRawArgumentFromModalComponent(modalComponent);
            var rawArgumentTypeInformation = parameter.GetTypeInformation();
            if (rawArgument.Count == 0 && !rawArgumentTypeInformation.IsStringLike)
            {
                return;
            }

            if (rawArgument.Count > 1 && !rawArgumentTypeInformation.IsMultiString && !rawArgumentTypeInformation.IsEnumerable)
            {
                Throw.InvalidOperationException($"Invalid modal multi-string argument for parameter {parameter.Name} ({rawArgumentTypeInformation.ActualType}); must not contain multiple strings as the parameter accepts a single value.");
            }

            context.SetRawArgument(parameter, rawArgument);
        }

        // TODO: this is pretty ugly
        protected static bool PopulateSelectionComponentEntityArguments(IDiscordInteractionCommandContext context, IParameter parameter, IReadOnlyList<string> selectedValues, SelectionComponentType selectionComponentType)
        {
            if (selectionComponentType is not (>= SelectionComponentType.User and <= SelectionComponentType.Channel))
            {
                return false;
            }

            var typeInformation = parameter.GetTypeInformation();
            if (!typeInformation.IsEnumerable)
            {
                return false;
            }

            var selectedValueCount = selectedValues.Count;
            if (!typeof(ISnowflakeEntity).IsAssignableFrom(typeInformation.ActualType) || context.Interaction is not IEntityInteraction entityInteraction)
            {
                return false;
            }

            var entityArray = Unsafe.As<ISnowflakeEntity[]>(Array.CreateInstance(typeInformation.ActualType, selectedValueCount));
            var entities = entityInteraction.Entities;
            for (var i = 0; i < selectedValueCount; i++)
            {
                var entityId = Snowflake.Parse(selectedValues[i]);
                var entity = selectionComponentType switch
                {
                    SelectionComponentType.User => entities.Users[entityId],
                    SelectionComponentType.Role => entities.Roles[entityId],
                    SelectionComponentType.Mentionable => entities.Users.GetValueOrDefault(entityId)
                        ?? entities.Roles.GetValueOrDefault(entityId)
                        ?? entities.Channels[entityId] as ISnowflakeEntity,
                    SelectionComponentType.Channel => entities.Channels[entityId],
                    _ => Throw.InvalidOperationException<ISnowflakeEntity>("Unsupported entity selection type.")
                };

                entityArray[i] = entity;
            }

            context.SetArgument(parameter, entityArray);

            return true;
        }

        protected virtual MultiString GetRawArgumentFromModalComponent(IModalComponent modalComponent)
        {
            switch (modalComponent)
            {
                case IModalTextInputComponent textInputComponent:
                {
                    return new MultiString(textInputComponent.Value);
                }
                case IModalSelectionComponent selectionComponent:
                {
                    return ToMultiString(selectionComponent.Values);
                }
                case IModalFileUploadComponent fileUploadComponent:
                {
                    return ToMultiString(fileUploadComponent.AttachmentIds.Select(static id => id.ToString()));
                }
                case IModalRadioGroupComponent radioGroupComponent:
                {
                    return radioGroupComponent.Value != null
                        ? new MultiString(radioGroupComponent.Value)
                        : default;
                }
                case IModalCheckboxGroupComponent checkboxGroupComponent:
                {
                    return ToMultiString(checkboxGroupComponent.Values);
                }
                case IModalCheckboxComponent checkboxComponent:
                {
                    return new MultiString(checkboxComponent.Value.ToString());
                }
                case IModalColorPickerComponent colorPickerComponent:
                {
                    return colorPickerComponent.Value != null
                        ? new MultiString(colorPickerComponent.Value.Value.RawValue.ToString(CultureInfo.InvariantCulture))
                        : default;
                }
                default:
                {
                    ThrowNotImplementedException($"{nameof(BindValues)}.{nameof(GetRawArgumentFromModalComponent)}() does not support the modal component of type: {modalComponent.Type} (ID: {modalComponent.Id}).");
                    return default;
                }
            }
        }

        [DoesNotReturn]
        private static void ThrowNotImplementedException(string message)
        {
            throw new NotImplementedException(message);
        }

        private static MultiString ToMultiString(IEnumerable<string> values)
        {
            var multiString = MultiString.CreateList(out var list);
            foreach (var value in values)
            {
                list.Add(value.AsMemory());
            }

            return multiString;
        }
    }
}
