param([string]$AppId='PaperclipsXbox.Validation_g12f79srcpmaj!App')
# Activate the installed UWP through its application identity, not its EXE.
if(-not ('AscentActivation.Launcher' -as [type])){
Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
namespace AscentActivation {
 [ComImport,Guid("2e941141-7f97-4756-ba1d-9decde894a3d"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface IActivation { [PreserveSig] int ActivateApplication([MarshalAs(UnmanagedType.LPWStr)]string id,[MarshalAs(UnmanagedType.LPWStr)]string args,uint options,out uint process); }
 [ComImport,Guid("45BA127D-10A8-46EA-8AB7-56EA9078943C")] class Manager {}
 public static class Launcher {
  [DllImport("ole32.dll")] static extern int CoAllowSetForegroundWindow([MarshalAs(UnmanagedType.IUnknown)]object unknown,IntPtr reserved);
  public static uint Launch(string id){var manager=(IActivation)new Manager();CoAllowSetForegroundWindow(manager,IntPtr.Zero);uint pid;Marshal.ThrowExceptionForHR(manager.ActivateApplication(id,"",0,out pid));Marshal.ReleaseComObject(manager);return pid;}
 }
}
'@
}
[AscentActivation.Launcher]::Launch($AppId)
