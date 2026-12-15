using Kemet.DomainLock;

namespace NavisHelper
{
    /// <summary>
    /// Kemet fork: the Kemet Domain Lock for the engine (Kemet\KemetDomainLock.cs, an unchanged copy of the master in
    /// the private Kemet-Corporations/Kemet-KeyMaker repo). Not allowed on this PC = the MCP bridge does not start
    /// (RibbonLoader) and the Kemet - Helper pane shows "Kemet PCs only" (NavisHelperDockPanePlugin). The other
    /// NavisHelper commands have no button of their own (AddInLocation.None): they are reached only through the pane
    /// and the bridge. Decided once per Navisworks session; watch mode (Enforce = false) decides and logs only.
    /// </summary>
    internal static class KemetAccess
    {
        public static string PackageName
        {
            get
            {
                System.Version v = typeof(KemetAccess).Assembly.GetName().Version;
                return "NavisHelper (Kemet Navis Addons engine) " + (v == null ? "?" : v.ToString());
            }
        }

        public static bool ToolsEnabled
        {
            get
            {
                KemetDomainLock.Check(PackageName);
                return KemetDomainLock.ToolsEnabled;
            }
        }

        public static string LockedText { get { return KemetDomainLock.LockedText; } }
    }
}
