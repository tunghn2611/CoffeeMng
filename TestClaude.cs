using System;
using System.Diagnostics;

class Program {
    static void Main() {
        try {
            Process.Start(new ProcessStartInfo {
                FileName = "claude://",
                UseShellExecute = true
            });
            Console.WriteLine("Success: Opened claude:// protocol");
        } catch (Exception ex) {
            Console.WriteLine("Failed to open claude:// protocol: " + ex.Message);
            try {
                Process.Start(new ProcessStartInfo {
                    FileName = "https://claude.ai/chat",
                    UseShellExecute = true
                });
                Console.WriteLine("Success: Opened fallback https://claude.ai/chat");
            } catch (Exception ex2) {
                Console.WriteLine("Failed to open fallback URL: " + ex2.Message);
            }
        }
    }
}
