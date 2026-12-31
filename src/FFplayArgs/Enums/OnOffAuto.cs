namespace FFplayArgs.Enums
{
    /// <summary>
    /// Value of the ffplay options documented as "0=off 1=on -1=auto" (-bytes, -drp)
    /// </summary>
    public enum OnOffAuto
    {
        /// <summary>
        /// Let ffplay choose
        /// </summary>
        [Name("-1")]
        Auto,
        /// <summary>
        /// Off
        /// </summary>
        [Name("0")]
        Off,
        /// <summary>
        /// On
        /// </summary>
        [Name("1")]
        On,
    }
}
