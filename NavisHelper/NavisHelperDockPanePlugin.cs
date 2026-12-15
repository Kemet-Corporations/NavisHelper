using System;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using Autodesk.Navisworks.Api.Plugins;
using NavisHelper.Core;
using NavisHelper.WPF;

namespace NavisHelper
{
    [Plugin("NavisHelperDockPane", "CBC",
        DisplayName = "Kemet - Helper",
        ToolTip = "Kemet - Helper: model, colours, views and clash tools")]
    [DockPanePlugin(400, 600, FixedSize = false, AutoScroll = true)]
    public class NavisHelperDockPanePlugin : DockPanePlugin
    {
        public override Control CreateControlPane()
        {
            // Kemet fork: not allowed on this PC (Kemet Domain Lock) = a message instead of the pane, and no agent runtime.
            if (!KemetAccess.ToolsEnabled)
            {
                var locked = new Label
                {
                    Dock = DockStyle.Fill,
                    Text = KemetAccess.LockedText,
                    Padding = new Padding(16),
                    AutoSize = false,
                };
                locked.CreateControl();
                return locked;
            }

            Logger.Info("NavisHelperDockPanePlugin.CreateControlPane invoked.", "AgentHost");
            var wpfPanel = new NavisHelperPanel();
            var host = new ElementHost
            {
                Dock = DockStyle.Fill,
                Child = wpfPanel
            };
            host.CreateControl();
            Logger.Info("ElementHost created for NavisHelper dock pane.", "AgentHost");
            NavisHelper.Agent.AgentRuntime.Initialize(host);
            return host;
        }

        public override void DestroyControlPane(Control pane)
        {
            if (pane is ElementHost host)
            {
                IDisposable child = host.Child as IDisposable;
                host.Child = null;
                child?.Dispose();
                host.Dispose();
            }
            else
            {
                // Kemet fork: the "Kemet PCs only" label; no agent runtime was attached to it.
                pane?.Dispose();
                return;
            }

            NavisHelper.Agent.AgentRuntime.RestoreBackgroundControl();
        }
    }
}
