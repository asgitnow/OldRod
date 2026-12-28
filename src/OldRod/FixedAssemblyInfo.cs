#if MANUAL_BUILD_INFO
// Only used for standalone Roslyn csc builds (build.rsp). SDK-based projects generate
// their own assembly attributes, so these are compiled conditionally to avoid CS0579.
using System.Reflection;

[assembly: AssemblyTitle("OldRod (console-fix fork)")]
[assembly: AssemblyDescription("KoiVM devirtualisation utility - fork of Richard-NDC/OldRod with console and recompiler fixes")]
[assembly: AssemblyVersion("0.10.2.0")]
[assembly: AssemblyFileVersion("0.10.2.0")]
[assembly: AssemblyInformationalVersion("0.10.2.0")]
[assembly: AssemblyCopyright("Copyright 2019-2022 Washi; fork modifications")]
#endif
