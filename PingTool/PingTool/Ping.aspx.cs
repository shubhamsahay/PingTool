using System.Net.NetworkInformation;
using System;
using System.Web.UI;



namespace PingTool
{
    public partial class Ping : System.Web.UI.Page
    {
        protected void btnPing_Click(object sender, EventArgs e)
        {
            string host = txtIP.Text.Trim();
            txtResult.Text = "";

            if (string.IsNullOrEmpty(host))
            {
                txtResult.Text = "Please enter a valid IP or hostname.";
                return;
            }

            // ⚠️ Conflict fix: rename variable so it doesn’t clash with class name
            System.Net.NetworkInformation.Ping pingSender = new System.Net.NetworkInformation.Ping();

            try
            {
                for (int i = 0; i < 5; i++)  // Ping 5 times (similar to -t but limited)
                {
                    PingReply reply = pingSender.Send(host, 1000); // 1 sec timeout
                    if (reply.Status == IPStatus.Success)
                    {
                        txtResult.Text += $"Reply from {reply.Address}: time={reply.RoundtripTime}ms\n";
                    }
                    else
                    {
                        txtResult.Text += $"Ping failed: {reply.Status}\n";
                    }
                }
            }
            catch (Exception ex)
            {
                txtResult.Text = "Error: " + ex.Message;
            }
        }
    }
}
