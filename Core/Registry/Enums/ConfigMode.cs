namespace CKAN.Enums
{
    /// <summary>
    /// How config files are handled for an installed module.
    /// </summary>
    public enum ConfigMode
    {
        /// <summary>
        /// Module was not installed from base storage (legacy install from ZIP).
        /// This is the default/null state.
        /// </summary>
        Legacy = 0,
    
        /// <summary>
        /// Config files are copied per-profile (unique configs per profile).
        /// </summary>
        Unique = 1,
    
        /// <summary>
        /// Config files are hardlinked (shared across profiles using the same mod version).
        /// </summary>
        Shared = 2
    }
}