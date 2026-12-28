// Gives one device the WinUSB driver of Windows (winusb.inf), as choosing
// "WinUsb Device" by hand in Device Manager does.
using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;

public static class ArmDriver
{
    [StructLayout(LayoutKind.Sequential)]
    public struct DevInfo { public int cbSize; public Guid ClassGuid; public int DevInst; public IntPtr Reserved; }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct InstallParams
    {
        public int cbSize, Flags, FlagsEx;
        public IntPtr hwndParent, InstallMsgHandler, InstallMsgHandlerContext, FileQueue, ClassInstallReserved;
        public int Reserved;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string DriverPath;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct DriverInfo
    {
        public int cbSize, DriverType;
        public IntPtr Reserved;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string Description;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string MfgName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string ProviderName;
        public long DriverDate, DriverVersion;
    }

    const string UsbDeviceClass = "{88BAE032-5A81-49f0-BC3D-A4FF138216D6}";
    const int SPDRP_CLASSGUID = 8, SPDIT_CLASSDRIVER = 1;
    const int DI_ENUMSINGLEINF = 0x00010000, DI_FLAGSEX_ALLOWEXCLUDEDDRVS = 0x00000800;

    [DllImport("setupapi.dll", SetLastError = true)]
    static extern IntPtr SetupDiCreateDeviceInfoList(IntPtr classGuid, IntPtr parent);
    [DllImport("setupapi.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    static extern bool SetupDiOpenDeviceInfo(IntPtr set, string instanceId, IntPtr parent, int flags, ref DevInfo dev);
    [DllImport("setupapi.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    static extern bool SetupDiSetDeviceRegistryProperty(IntPtr set, ref DevInfo dev, int property, byte[] data, int size);
    [DllImport("setupapi.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    static extern bool SetupDiGetDeviceInstallParams(IntPtr set, ref DevInfo dev, ref InstallParams p);
    [DllImport("setupapi.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    static extern bool SetupDiSetDeviceInstallParams(IntPtr set, ref DevInfo dev, ref InstallParams p);
    [DllImport("setupapi.dll", SetLastError = true)]
    static extern bool SetupDiBuildDriverInfoList(IntPtr set, ref DevInfo dev, int type);
    [DllImport("setupapi.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    static extern bool SetupDiEnumDriverInfo(IntPtr set, ref DevInfo dev, int type, int index, ref DriverInfo driver);
    [DllImport("setupapi.dll")]
    static extern bool SetupDiDestroyDeviceInfoList(IntPtr set);
    [DllImport("newdev.dll", SetLastError = true)]
    static extern bool DiInstallDevice(IntPtr parent, IntPtr set, ref DevInfo dev, ref DriverInfo driver,
                                       int flags, out bool needReboot);

    static void Must(bool ok, string step)
    {
        if (ok) return;
        int error = Marshal.GetLastWin32Error();
        throw new Exception(step + ": " + new Win32Exception(error).Message + " (0x" + error.ToString("X8") + ")");
    }

    public static void UseWinUsb(string instanceId)
    {
        IntPtr set = SetupDiCreateDeviceInfoList(IntPtr.Zero, IntPtr.Zero);
        Must(set != new IntPtr(-1), "device list");
        try
        {
            DevInfo dev = new DevInfo();
            dev.cbSize = Marshal.SizeOf(typeof(DevInfo));
            Must(SetupDiOpenDeviceInfo(set, instanceId, IntPtr.Zero, 0, ref dev), "open device");

            byte[] usbClass = Encoding.Unicode.GetBytes(UsbDeviceClass + "\0");
            Must(SetupDiSetDeviceRegistryProperty(set, ref dev, SPDRP_CLASSGUID, usbClass, usbClass.Length), "device class");

            InstallParams p = new InstallParams();
            p.cbSize = Marshal.SizeOf(typeof(InstallParams));
            Must(SetupDiGetDeviceInstallParams(set, ref dev, ref p), "read options");
            p.Flags |= DI_ENUMSINGLEINF;
            p.FlagsEx |= DI_FLAGSEX_ALLOWEXCLUDEDDRVS;
            p.DriverPath = Environment.GetEnvironmentVariable("windir") + @"\INF\winusb.inf";
            Must(SetupDiSetDeviceInstallParams(set, ref dev, ref p), "set options");
            Must(SetupDiBuildDriverInfoList(set, ref dev, SPDIT_CLASSDRIVER), "list drivers");

            DriverInfo driver = new DriverInfo();
            driver.cbSize = Marshal.SizeOf(typeof(DriverInfo));
            Must(SetupDiEnumDriverInfo(set, ref dev, SPDIT_CLASSDRIVER, 0, ref driver), "find WinUsb Device");

            bool reboot;
            Must(DiInstallDevice(IntPtr.Zero, set, ref dev, ref driver, 0, out reboot), "install");
        }
        finally { SetupDiDestroyDeviceInfoList(set); }
    }
}
