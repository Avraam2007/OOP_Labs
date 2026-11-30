using NOptional;
using Spectre.Console;
using Spectre.Console.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace OOP_Main.UI {
    public class UIHelper {
        public delegate string ConsolePromptHandler(string text); // Func<string, string>

        #region Console elements

        protected static string EscapeMarkup(string text) => Markup.Escape(text);
        protected static void StatusSpinner(string text, Action actionDuringLoading = null, int loadingTimeInMs = 2400) {
            IOptional<Action> DoSmth = Optional.OfNullable(actionDuringLoading);
            AnsiConsole.Status()
                .Start(text, ctx => {
                    DoSmth.GetValueOrElse(() => { })();
                    Thread.Sleep(loadingTimeInMs);
                });
        }

        protected static T PromptWithDefaultValue<T>(string text, T defaultValue) {
            T value = AnsiConsole.Ask(text, defaultValue);

            return value is string val ? (T)(object)EscapeMarkup(val) : value;
        }

        protected static T DefaultTextPrompt<T>(string text) {
            var prompt = new TextPrompt<T>(text);
            T value = AnsiConsole.Prompt(prompt);

            return value is string val ? (T)(object)EscapeMarkup(val) : value;
        }

        public static void DefaultMarkupOutput(string text) {
            AnsiConsole.MarkupLine(text);
  
        }

        public static void DefaultErrorOutput(string message) {
            DefaultMarkupOutput($"[red bold]{EscapeMarkup(message)}[/]");
        }

        public static void DefaultSuccessOutput(string message) {
            DefaultMarkupOutput($"[green bold]{message}[/]");
        }

        protected static void ClearConsole() {
            AnsiConsole.Clear();
        }

        protected static ConsolePromptHandler PasswordPrompt = text => {
            var passwordPrompt = new TextPrompt<string>(text)
                .Secret();

            return AnsiConsole.Prompt(passwordPrompt);
        };

        protected static void InternalFlashCard(Dictionary<string, IRenderable> dataForCard) {
            var contentElements = dataForCard.Values.ToList();
            var content = new Rows(contentElements);
            var panel = new Panel(content)
            .BorderColor(Color.Blue)
            .Padding(4, 2);

            AnsiConsole.Write(panel);
        }

        protected static Panel HeaderPanel(string text, Color panelColor) {
            return new Panel(
                new Markup($"[bold]{text}[/]", new Style(foreground: panelColor))
            )
            .BorderColor(panelColor);
        }

        protected static Rule RuleLine() {
            return new Rule();
        }

        protected static void ShowHeader(string text) {
            ClearConsole();
            var logoPanel = HeaderPanel(text, Color.Blue).Padding(2, 2);

            var header = new Padder(logoPanel);

            AnsiConsole.Write(header);
            AnsiConsole.Write(RuleLine());
        }

        protected static string BackToMenuPrompt(params string[] extraOptions) {
            var options = extraOptions
                .Where(option => !string.IsNullOrWhiteSpace(option))
                .Prepend("Back to menu")
                .ToArray();

            StringBuilder sb = new StringBuilder();
            sb.Append("\nPress ESC or Enter to back to menu");
            for (int i = 1; i < options.Length; i++) {
                sb.Append($", or choose [yellow]\"{options[i]}\"[/] option");
            }
            sb.Append(':');

            string title = sb.ToString();

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title(title)
                    .AddCancelResult("Back to menu")
                    .DefaultValue("Back to menu")
                    .AddChoices(options));

            return choice;
        }

        protected static bool DefaultConfirm(string text, bool defaultValue = true) {
            return AnsiConsole.Confirm(text, defaultValue);
        }

        #endregion
    }
}
