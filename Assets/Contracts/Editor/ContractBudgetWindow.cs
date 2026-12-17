using System.Globalization;
using UnityEditor;
using UnityEngine;

namespace MyMangaPublisher.Contracts.Editor
{
    public sealed class ContractBudgetWindow : EditorWindow
    {
        private static readonly string[] Intervals = { "Weekly", "Every two weeks", "Monthly" };
        private static readonly string[] SalaryPeriods = { "Annual", "Monthly" };
        private static readonly string[] Prices = { "One-shot total", "Per chapter", "Full arc total", "Annual salary", "Per chapter" };
        private PublisherBudget budget;
        private Vector2 scroll;
        private int nextId, wages, rent, bank, weeks, chapters, price, frequency, salaryPeriod;
        private ContractKind kind;
        private bool showAdd;
        private string lastPayment;
        private BailoutQuote? preview;

        [MenuItem("Tools/My Manga Publisher/Weekly Contract Budget")]
        public static void Open()
        {
            var window = GetWindow<ContractBudgetWindow>("Weekly Contract Budget");
            window.minSize = new Vector2(600, 460);
        }

        private void OnEnable() => ResetExample();

        private void ResetExample()
        {
            budget = PayrollExample.Create();
            preview = null;
            nextId = 6;
            wages = 2520;
            rent = 480;
            bank = (int)(PayrollExample.BankPayoffCents / 100);
            weeks = 48;
            chapters = 4;
            price = 8000;
            frequency = 0;
            salaryPeriod = 0;
            kind = ContractKind.OneShot;
            lastPayment = "Sample cash starts at $100,000. No sales or loan payments are simulated.";
        }

        private static string Money(long cents) =>
            (cents / 100m).ToString("C2", CultureInfo.GetCultureInfo("en-US"));

        private static void Amount(string label, long cents)
        {
            EditorGUILayout.LabelField(label, Money(cents));
        }

        private static int Dollars(string label, int value) =>
            Mathf.Max(0, EditorGUILayout.DelayedIntField(label + " ($)", value));

        private PaymentPlan NewPlan()
        {
            long cents = 100L * price;
            int interval = 1 << frequency;
            switch (kind)
            {
                case ContractKind.OneShot: return PaymentPlan.OneShot(cents);
                case ContractKind.PerChapter: return PaymentPlan.Chapters(cents, interval, chapters);
                case ContractKind.PerArc: return PaymentPlan.Arc(cents, interval, chapters);
                case ContractKind.Salary: return salaryPeriod == 0
                    ? PaymentPlan.Salary(cents, weeks)
                    : PaymentPlan.MonthlySalary(cents, weeks);
                default: return PaymentPlan.WholeTitle(cents, interval);
            }
        }

        private void OnGUI()
        {
            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.Space(8);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label("Week " + budget.NextWeek + "    /    " + budget.Contracts.Count + " active contracts", EditorStyles.boldLabel);
                if (GUILayout.Button("Reset sample", GUILayout.Width(120)))
                {
                    ResetExample();
                    GUIUtility.ExitGUI();
                }
            }
            EditorGUILayout.HelpBox(lastPayment, MessageType.None);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUI.BeginChangeCheck();
                wages = Dollars("Weekly staff wages", wages);
                rent = Dollars("Weekly rent", rent);
                if (EditorGUI.EndChangeCheck())
                {
                    budget.SetWeeklyCosts(wages * 100L, rent * 100L);
                    preview = null;
                }
                Amount("Cash on hand", budget.CashCents);
                Amount("Mangaka installments", budget.WeeklyContractCents);
                if (GUILayout.Button("Pay week " + budget.NextWeek + "    " + Money(budget.WeeklyExpensesCents), GUILayout.Height(30)))
                {
                    int week = budget.NextWeek;
                    long paid = budget.PayWeek(week);
                    preview = null;
                    lastPayment = "Week " + week + " paid    " + Money(paid) + "    /    Cash remaining    " + Money(budget.CashCents);
                    GUIUtility.ExitGUI();
                }
            }

            EditorGUILayout.Space(6);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label("Contract", EditorStyles.boldLabel, GUILayout.Width(138));
                GUILayout.Label("Weeks left", EditorStyles.boldLabel, GUILayout.Width(80));
                GUILayout.Label("This week", EditorStyles.boldLabel, GUILayout.Width(100));
                GUILayout.Label("Next 12 weeks", EditorStyles.boldLabel, GUILayout.Width(105));
            }
            int remove = 0, delay = 0;
            foreach (var c in budget.Contracts)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.Label("#" + c.Id + "   " + c.Plan.Kind, GUILayout.Width(138));
                    GUILayout.Label(c.RemainingWeeks?.ToString() ?? "Open", GUILayout.Width(80));
                    GUILayout.Label(Money(c.NextCents), GUILayout.Width(100));
                    GUILayout.Label(Money(c.ForecastCents(12)), GUILayout.Width(105));
                    using (new EditorGUI.DisabledScope(c.Plan.Kind == ContractKind.Salary))
                        if (GUILayout.Button(c.DelayWeeks == 0 ? "Delay 1 wk" : "Resume", GUILayout.Width(80))) delay = c.Id;
                    if (GUILayout.Button("End", GUILayout.Width(48))) remove = c.Id;
                }
            }
            if (remove > 0 || delay > 0)
            {
                if (remove > 0) budget.End(remove);
                else if (budget.TryGet(delay, out var c)) budget.SetDelay(delay, c.DelayWeeks == 0 ? 1 : 0);
                preview = null;
                GUIUtility.ExitGUI();
            }
            showAdd = EditorGUILayout.Foldout(showAdd, "Add a signed contract", true);
            if (showAdd)
            {
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    kind = (ContractKind)EditorGUILayout.EnumPopup("Agreement", kind);
                    if (kind == ContractKind.Salary)
                        salaryPeriod = EditorGUILayout.Popup("Salary basis", salaryPeriod, SalaryPeriods);
                    price = Dollars(kind == ContractKind.Salary && salaryPeriod == 1
                        ? "Monthly salary" : Prices[(int)kind], price);
                    if (kind == ContractKind.Salary)
                        weeks = Mathf.Clamp(EditorGUILayout.IntField("Paid weeks", weeks), 1, 2400);
                    else if (kind != ContractKind.OneShot)
                    {
                        frequency = EditorGUILayout.Popup("Release interval", frequency, Intervals);
                        if (kind != ContractKind.WholeTitle)
                            chapters = Mathf.Clamp(EditorGUILayout.IntField("Covered chapters", chapters), 1, 2400);
                    }
                    using (new EditorGUI.DisabledScope(price == 0))
                        if (GUILayout.Button("Sign contract"))
                        {
                            budget.Sign(nextId++, NewPlan());
                            preview = null;
                            GUIUtility.ExitGUI();
                        }
                }
            }
            EditorGUILayout.Space(6);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUILayout.Label("Bailout preview    /    12 weeks starting now", EditorStyles.boldLabel);
                EditorGUI.BeginChangeCheck();
                bank = Dollars("Bank payoff", bank);
                if (EditorGUI.EndChangeCheck()) preview = null;
                if (!preview.HasValue) preview = budget.QuoteBailout(bank * 100L);
                BailoutQuote quote = preview.Value;
                Amount("Contract obligations", quote.ContractCents);
                Amount("Reserve paid to publisher", quote.ReserveCents);
                Amount("New family loan", quote.PrincipalCents);
            }
            EditorGUILayout.HelpBox("Temporary test data. End stops future payments without calculating a cancellation fee. The preview does not take out a loan.", MessageType.Info);
            EditorGUILayout.EndScrollView();
        }
    }
}
