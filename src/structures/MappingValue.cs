namespace ymd21_multifunction_pad.src.structures
{
    internal record MappingValue
    {
        public string Value { get; set; } = "";
        public int Column { get; set; }
        public int Row { get; set; }
    }
}
