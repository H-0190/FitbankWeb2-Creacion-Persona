using System;
using System.Collections.Generic;
using System.Data;
using UiPath.CodedWorkflows;
using UiPath.Core;
using UiPath.Core.Activities.Storage;
using UiPath.Excel;
using UiPath.Excel.Activities;
using UiPath.Excel.Activities.API;
using UiPath.Excel.Activities.API.Models;
using UiPath.Mail.Activities.Api;
using UiPath.Orchestrator.Client.Models;
using UiPath.Testing;
using UiPath.Testing.Activities.TestData;
using UiPath.Testing.Activities.TestDataQueues.Enums;
using UiPath.Testing.Enums;
using UiPath.UIAutomationNext.API.Contracts;
using UiPath.UIAutomationNext.API.Models;
using UiPath.UIAutomationNext.Enums;

namespace FitbankWeb2CreacionPersona
{
    public static class Extensiones
    {
        public static void ClickWithComplexVerify(this UiTargetApp Screen,
            dynamic TargetClick, ClickOptions ClickOptions,
            dynamic TargetVerify, dynamic TargetError,
            double timeout, int maxRetries = 3, dynamic TargetRetry = null, double delayBafore = 0.2)
        {
            int attempts = 0;
            if (TargetRetry == null)
            {
                TargetRetry = TargetClick;
            }

            Screen.Click(TargetClick, ClickOptions);

            while (true)
            {
                var Result = CheckAppStateParallel(TargetVerify, timeout, TargetError, timeout, delayBafore, delayBafore);
                if (Result.Item1)
                {
                    return;
                }
                else
                {
                    if (attempts >= maxRetries)
                    {
                        throw new Exception("Número máximo de reintentos alcanzado. Error persistente en la verificación.");
                    }
                    Screen.Click(TargetRetry, ClickOptions);
                }
                attempts++;
            }
        }
        public static (bool, bool) CheckAppStateParallel(dynamic target1, double timeout1, dynamic target2, double timeout2, double delayBefore1 = 0.2, double delayBefore2 = 0.2)
        {
            bool Rama1 = false;
            bool Rama2 = false;
            var IngresoParallel = new System.Activities.Statements.Parallel
            {
                CompletionCondition = true,
                Branches =
                {
                    new System.Activities.Statements.Sequence
                    {
                    Activities =
                        {
                            new UiPath.UIAutomationNext.Activities.NCheckState
                            {
                                Exists = new System.Activities.OutArgument<bool>((ctx) => Rama1),
                                Timeout = timeout1,
                                Target = TAfromIED(target1),
                                EnableIfExists = false,
                                EnableIfNotExists = false,
                                Mode = NCheckStateMode.WaitAppear,
                                CheckVisibility  = false,
                                DelayBefore = delayBefore1
                            }
                        }
                    },
                    new System.Activities.Statements.Sequence
                    {
                    Activities =
                        {
                            new UiPath.UIAutomationNext.Activities.NCheckState
                            {
                                Exists = new System.Activities.OutArgument<bool>((ctx) => Rama2),
                                Timeout = timeout2,
                                Target = TAfromIED(target2),
                                EnableIfExists = false,
                                EnableIfNotExists = false,
                                Mode = NCheckStateMode.WaitAppear,
                                CheckVisibility  = false,
                                DelayBefore = delayBefore2
                            }
                        }
                    }
                }
            };
            System.Activities.WorkflowInvoker.Invoke(IngresoParallel);
            return (Rama1, Rama2);
        }
        public static bool CheckAppState(dynamic target, double timeout, object ScreenObject = null,string ScreenUiElement = null, double delayBefore = 0.2, bool AttachCheck = false,NCheckStateMode Mode = NCheckStateMode.WaitAppear,NWindowResize Resize = NWindowResize.Maximize)
        {
            bool checkResult = false;
            if(ScreenObject != null && ScreenUiElement == null)
            {
                string ID = GetReference(ScreenObject);

                var checkState = new System.Activities.Statements.Sequence
                {
                    Activities =
                    {
                        new UiPath.UIAutomationNext.Activities.NApplicationCard
                        {
                            OpenMode = new System.Activities.InArgument<NAppOpenMode>(NAppOpenMode.Never),
                            WindowResize = Resize,
                            TargetApp = new UiPath.UIAutomationNext.TargetApp{Reference = ID},
                            Body = new System.Activities.ActivityAction<object>
                            {
                                Argument = new System.Activities.DelegateInArgument<object>{Name="WSSessionData"},
                                Handler = new System.Activities.Statements.Sequence
                                {
                                    Activities =
                                    {
                                        new UiPath.UIAutomationNext.Activities.NCheckState
                                        {
                                            Exists = new System.Activities.OutArgument<bool>((ctx) => checkResult),
                                            Timeout = timeout,
                                            Target = TAfromIED(target),
                                            EnableIfNotExists = false,
                                            EnableIfExists = false,
                                            Mode = Mode,
                                            CheckVisibility  = false,
                                            DelayBefore = delayBefore,
                                            IsLoose = AttachCheck,
                                        }
                                    }
                                }
                            }
                        }
                    }
                };
                System.Activities.WorkflowInvoker.Invoke(checkState);
            }
            else if (ScreenObject == null && ScreenUiElement != null)
            {   
                var checkState = new System.Activities.Statements.Sequence
                {
                    Activities =
                    {
                        new UiPath.UIAutomationNext.Activities.NApplicationCard
                        {
                            OpenMode = new System.Activities.InArgument<NAppOpenMode>(NAppOpenMode.Never),
                            WindowResize = Resize,
                            TargetApp = new UiPath.UIAutomationNext.TargetApp{Selector=new System.Activities.InArgument<string>(ScreenUiElement)},
                            Body = new System.Activities.ActivityAction<object>
                            {
                                Argument = new System.Activities.DelegateInArgument<object>{Name="WSSessionData"},
                                Handler = new System.Activities.Statements.Sequence
                                {
                                    Activities =
                                    {
                                        new UiPath.UIAutomationNext.Activities.NCheckState
                                        {
                                            Exists = new System.Activities.OutArgument<bool>((ctx) => checkResult),
                                            Timeout = timeout,
                                            Target = TAfromIED(target),
                                            EnableIfNotExists = false,
                                            EnableIfExists = false,
                                            Mode = Mode,
                                            CheckVisibility  = false,
                                            DelayBefore = delayBefore,
                                            IsLoose = AttachCheck,
                                        }
                                    }
                                }
                            }
                        }
                    }
                };
                System.Activities.WorkflowInvoker.Invoke(checkState); 
            }

            return checkResult;
        }

        public static void CloseTab(this UiPath.UIAutomationNext.API.Contracts.IUiAutomationAppService uiAutomation, string Target)
        {
            System.Activities.Variable<Browser> Navegador = new System.Activities.Variable<Browser> { Name = "Navegador" };

            var CerrarNavegador = new System.Activities.Statements.Sequence
            {
                Variables = { Navegador },
                Activities =
                {
                    new UiPath.Core.Activities.BrowserScope{UiBrowser = new System.Activities.OutArgument<Browser>(Navegador),BrowserType=BrowserType.Chrome,Selector= Target},
                    new UiPath.Core.Activities.CloseTab{Browser = Navegador}
                }
            };
            System.Activities.WorkflowInvoker.Invoke(CerrarNavegador);
        }
        public static bool AttachWithPolling(this UiPath.UIAutomationNext.API.Contracts.IUiAutomationAppService uiAutomation, dynamic Target, TargetAppOptions AppOptions, ref bool cancelRequested)
        {
            double Timeout = AppOptions.Timeout;
            AppOptions.Timeout = 1;
            AppOptions.ContinueOnError = true;
            UiTargetApp TargetApp = null;

            double Timer = 0;
            while (Timer < Timeout)
            {
                if (cancelRequested)
                {
                    return false;
                }
                TargetApp = uiAutomation.Attach(Target, AppOptions);
                if (TargetApp != null)
                {
                    return true;
                }
                Timer++;
            }

            return false;
        }

        public static bool WaitStateWithPolling(this UiTargetApp Screen, dynamic Target, double Timeout, ref bool cancelRequested, NCheckStateMode Mode = NCheckStateMode.WaitAppear, Dictionary<string, string> Variables = null)
        {
            IsEnabledOptions EnableOptions = new IsEnabledOptions() { };
            if (Variables != null)
            {
                EnableOptions.Variables = Variables;
            }
            EnableOptions.ContinueOnError = true;
            EnableOptions.DelayBefore = 0;
            EnableOptions.Timeout = 0.5;

            double Timer = 0;

            while (Timer < Timeout * 2)
            {
                if (cancelRequested)
                {
                    return false;
                }
                if (Target is string)
                {
                    if (Screen.IsEnabled(target: Target, isEnabledOptions: EnableOptions))
                    {
                        return true;
                    }
                }
                else
                {
                    if (Screen.IsEnabled(elementDescriptor: Target, isEnabledOptions: EnableOptions))
                    {
                        return true;
                    }
                }
                Timer = Timer + 1;
            }

            return false;
        }
        public static void TypeIntoWithVerify(this UiTargetApp Screen, dynamic TargetTypeInto, TypeIntoOptions TypeOptions, dynamic TargetVerify = null, CheckStateOptions VerifyOptions = null, int Retries = 2)
        {
            if (TargetVerify == null)
            {
                Screen.TypeInto(TargetTypeInto, TypeOptions);
            }
            else
            {
                bool Verify = false;
                int i = 0;
                Screen.TypeInto(TargetTypeInto, TypeOptions);
                while (!Verify)
                {
                    Verify = Screen.WaitState(TargetVerify, VerifyOptions);
                    if (!Verify)
                    {
                        if (i == Retries)
                        {
                            throw new Exception();
                        }
                        else
                        {
                            Screen.TypeInto(TargetTypeInto, TypeOptions);
                        }
                    }
                    i++;
                }
            }
        }
        public static void ClickWithVerify(this UiTargetApp Screen, dynamic TargetClick, ClickOptions ClickOptions, dynamic TargetVerify = null, CheckStateOptions VerifyOptions = null, int Retries = 2)
        {
            if (TargetVerify == null)
            {
                Screen.Click(TargetClick, ClickOptions);
            }
            else
            {
                bool Verify = false;
                int i = 0;
                Screen.Click(TargetClick, ClickOptions);
                while (!Verify)
                {
                    Verify = Screen.WaitState(TargetVerify, VerifyOptions);
                    if (!Verify)
                    {
                        if (i == Retries)
                        {
                            throw new Exception();
                        }
                        else
                        {
                            Screen.Click(TargetClick, ClickOptions);
                        }
                    }
                    i++;
                }
            }
        }
        public static CheckStateOptions NewVerifyOptions(double Timeout = 10, Dictionary<string, string> Variables = null, NCheckStateMode Mode = NCheckStateMode.WaitAppear)
        {
            var OptionsVerify = new CheckStateOptions() { Mode = Mode };
            OptionsVerify.Timeout = Timeout;
            OptionsVerify.CheckVisibility = false;

            if (Variables != null)
            {
                OptionsVerify.Variables = Variables;
            }
            return OptionsVerify;
        }
        public static ClickOptions NewClickOptions(double Timeout = 30, Dictionary<string, string> Variables = null, NClickType ClickType = NClickType.Single, NMouseButton Button = NMouseButton.Left, bool IfDisabled = false, NChildInteractionMode Interaction = NChildInteractionMode.SameAsCard)
        {
            var OptionsClick = new ClickOptions() { MouseButton = NMouseButton.Left };
            OptionsClick.ClickType = ClickType;
            OptionsClick.Timeout = Timeout;
            OptionsClick.MouseButton = Button;
            OptionsClick.AlterIfDisabled = IfDisabled;
            OptionsClick.InteractionMode = Interaction;
            //OptionsClick.ActivateBefore = false;

            if (Variables != null)
            {
                OptionsClick.Variables = Variables;
            }

            return OptionsClick;
        }
        public static TypeIntoOptions NewTypeIntoOptions(string Text, float Timeout = 30, bool AutoVerify = true, float AutoVerifyTimeout = 10, bool IfDisabled = false, Dictionary<string,string> Variables = null,NChildInteractionMode Interaction = NChildInteractionMode.SameAsCard)
        {
            var OptionsType = new TypeIntoOptions() { Text = Text };
            OptionsType.Timeout = Timeout;
            OptionsType.AlterIfDisabled = IfDisabled;
            OptionsType.InteractionMode = Interaction;
            //OptionsType.ActivateBefore = false;
            if (Variables != null)
            {
                OptionsType.Variables = Variables;
            }

            if (AutoVerify)
            {
                OptionsType.VerifyOptions = new VerifyOptions() { ExpectedText = Text, Timeout = AutoVerifyTimeout, Retry = true, Mode = NVerifyMode.Appears };
            }

            return OptionsType;

        }
        public static TargetAnchorableModel TAMfromIED(object IEDtarget)
        {
            string ID = GetReference(IEDtarget);

            var targetAnchorableModel = new TargetAnchorableModel
            {
                TargetType = TargetType.SelectorBased,
                Reference = ID,
                Visibility = NElementVisibility.Interactive
            };

            return targetAnchorableModel;
        }

        public static UiPath.UIAutomationNext.TargetAnchorable TAfromIED(object IEDtarget)
        {
            string ID = GetReference(IEDtarget);

            var targetAnchorable = new UiPath.UIAutomationNext.TargetAnchorable
            {
                TargetType = TargetType.SelectorBased,
                Reference = ID,
                Visibility = NElementVisibility.Interactive
            };

            return targetAnchorable;
        }
        public static string GetReference(object IEDtarget)
        {
            //TargetAnchorableModel from IElementDescriptor
            //Trabajar con reflexion al se una entrada de tipo variable en compilacion
            //Obtener el metodo GetDefinition
            var MethodInfo = IEDtarget.GetType().GetMethod("GetDefinition");
            //Invocar GetDefinition
            var IEDdefinition = MethodInfo.Invoke(IEDtarget, null);
            //Obtener la propiedad Reference
            var Reference = IEDdefinition.GetType().GetProperty("Reference");
            string ID = Reference.GetValue(IEDdefinition).ToString();
            
            return ID;
        }
    }
}