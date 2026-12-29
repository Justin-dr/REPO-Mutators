namespace Mutators.Localization
{
    public struct LocalizedEntry
    {
        internal string Value { get; }
        internal bool IsSmart { get; }

        internal LocalizedEntry(string value, bool isSmart = false)
        {
            Value = value;
            IsSmart = isSmart;
        }
    }
}