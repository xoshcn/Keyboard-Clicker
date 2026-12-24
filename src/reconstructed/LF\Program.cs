using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace LF;

internal static class Program
{
	[STAThread]
	private static void Main(string[] args)
	{
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		Rectangle workingArea = Screen.FromPoint(Cursor.Position).WorkingArea;
		using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero))
		{
			UI.Scale = Math.Min(graphics.DpiX / 96f, Math.Min((float)(workingArea.Width - 8) / 1144f, (float)(workingArea.Height - 12) / 756f));
		}
		if (args.Length > 0 && args[0] == "--self-test")
		{
			SelfTest.Run((args.Length > 1) ? args[1] : "verification");
			return;
		}
		bool createdNew;
		using Mutex mutex = new Mutex(initiallyOwned: true, "Local\\LF-KeyRepeater-v2", out createdNew);
		if (!createdNew)
		{
			MessageBox.Show("连发助手已经在运行，请从任务栏打开。", "LF 连发助手");
			return;
		}
		bool createdNew2;
		using (Mutex mutex2 = new Mutex(initiallyOwned: true, "Local\\LF-KeyRepeater-2026", out createdNew2))
		{
			MainForm mainForm = new MainForm(demo: false);
			if (!createdNew2)
			{
				mainForm.LegacyGuard = mutex2;
			}
			Application.Run(mainForm);
			if (mainForm.LegacyGuard == null)
			{
				mutex2.ReleaseMutex();
			}
		}
		mutex.ReleaseMutex();
	}
}
