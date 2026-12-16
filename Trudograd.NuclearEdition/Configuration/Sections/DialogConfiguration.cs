using System;

namespace Trudograd.NuclearEdition
{
    [ConfigurationSection("Changes the behavior of the dialog interface.")]
    public sealed class DialogConfiguration
    {
        [ConfigurationValue(DialogChanceRepresentation.DoNotDisplay, "[default] do not display success chance")]
        [ConfigurationValue(DialogChanceRepresentation.Segments, "chance is indicated by color segments")]
        [ConfigurationValue(DialogChanceRepresentation.Gradient, "chance is indicated by color gradient")]
        [ConfigurationValue(DialogChanceRepresentation.Percent, "chance is indicated as a percentage")]
        [ConfigurationValue(DialogChanceRepresentation.Value, "exact requirements will be indicated")]
        public DialogChanceRepresentation DisplayChanceSuccess { get; set; }

        [ConfigurationValue("20", "[default] absolute value of the inaccuracy")]
        public Int32 DisplayChanceAbsoluteInaccuracy { get; set; } = 20;

        [ConfigurationValue("0", "[default] relative inaccuracy percentage")]
        public Int32 DisplayChanceRelativeInaccuracy { get; set; }

        [ConfigurationValue("1", "[default] absolute inaccuracy for primary stat checks (primary stats max out around 11)")]
        public Int32 DisplayChanceStatInaccuracy { get; set; } = 1;

        [ConfigurationValue("50", "[default] probability checks below this percentage are shown in red")]
        public Int32 ProbabilityLowThreshold { get; set; } = 50;

        [ConfigurationValue("80", "[default] probability checks at or above this percentage are shown in green; values in between are yellow")]
        public Int32 ProbabilityHighThreshold { get; set; } = 80;
    }

    public enum DialogChanceRepresentation
    {
        DoNotDisplay = 0,
        Segments = 1,
        Gradient = 2,
        Percent = 3,
        Value = 4
    }
}
