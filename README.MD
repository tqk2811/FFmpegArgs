# FFmpegArgs
**FFmpegArgs** is a cli-wrapper library support generate argument for ffmpeg executable.  
The standout feature that many cli-wrapper libraries don't have is the **FFmpeg FilterGraph** system.

Get it on [NuGet Package](https://www.nuget.org/packages?q=FFmpegArgs)  
📖 Examples grouped by feature: [docs/EXAMPLES.md](docs/EXAMPLES.md)  
⬆️ Upgrading from 2.2: [docs/MIGRATION-3.0.md](docs/MIGRATION-3.0.md)  
📝 Commit message rules (English, Conventional Commits): [docs/COMMIT_CONVENTION.md](docs/COMMIT_CONVENTION.md)  
________________________________________  
- Support file/url/pipe in/output.
- Works on most systems - if ffmpeg can execution.
- Generated & tested against **ffmpeg n9.0** (recommend ffmpeg ≥ 8.0; filter scripts need ffmpeg ≥ 7.0)
- 130+ filters, add more in future 
- 380+ filters auto-generate

# Example
``` Csharp
FFmpegArg ffmpegArg = new FFmpegArg()
    .OverWriteOutput();//global extension

var green_video = ffmpegArg.AddVideoInput(
        new VideoFileInput(@"chromakey.mp4")
            .SsPosition(TimeSpan.FromSeconds(0.5))//input extension ( -ss )
            .AndSet(
                x => x.ImageInputAVStream//input video stream
                    .R(24)//input, video, per-stream extension ( -r )
            )
    );
var background_videoMap = ffmpegArg.AddVideoInput(new VideoFileInput(@"background.mp4")
    .SsPosition(TimeSpan.FromSeconds(1))
    .ToPosition(TimeSpan.FromSeconds(10)));

var image_maps = green_video.ImageMaps.First()
    .ColorKeyFilter()//ColorKey Filter
        .Color(Color.FromArgb(101, 220, 8))
        .Similarity(0.25f)
        .Enable("between(t,0,10)").MapOut//Filter had ITimelineSupport
    .ScaleFilter().W("iw/3").H("ih/3").MapOut//Scale Filter
    .SplitFilter(2).MapsOut;//Split Filter

var overlay_map = image_maps.First()
    //overlay color_key on-center background_video
    .OverlayFilterOn(background_videoMap.ImageMaps.First()).X("(W-w)/2").Y("(H-h)/2").MapOut;

VideoFileOutput videoFileOutput = new VideoFileOutput(@"out.mp4", overlay_map, background_videoMap.AudioMaps.First())
    .T(TimeSpan.FromSeconds(5))//output extension ( -t )
    ;
videoFileOutput.ImageStream
    .R(24)//output, video, per-stream extension ( -r )
    .G(0)//output, video, per-stream extension
    .H264_libx264_Codec(x => x.RcLookahead(0));//codec

ffmpegArg.AddOutput(videoFileOutput);

ffmpegArg.AddOutput(
    new VideoFileOutput(@"out2.mp4", image_maps.Last(), background_videoMap.AudioMaps.First())
    .AndSet(x => x.ImageStream.R(30)));

var renderResult = ffmpegArg
    .Render(c => c
        .WithFFmpegBinaryPath("path to ffmpeg")//or default ffmpeg from PATH
        .WithWorkingDirectory("path to working folder")//or default Directory.GetCurrentDirectory()
    )
    .Execute();
```
For more example, see `FFmpegArgs.Test`  

## ffplay
Package `FFplayArgs`. ffplay takes exactly one input and has no `-filter_complex`: video filters become `-vf`, audio filters `-af`.
Each graph starts from one stream of the input, and its open output is what ffplay plays.
``` Csharp
using FFplayArgs;
using FFplayArgs.Enums;

FFplayArg ffplayArg = new FFplayArg()
    .AutoExit()
    .Volume(50)
    .Sync(SyncType.Audio);

var input = ffplayArg.AddInput(new VideoFileInput("video.mp4"));
input.ImageMaps.First().ScaleFilter().W("640").H("-2");//-vf
input.AudioMaps.First().VolumeFilter("0.5");//-af

var playResult = await ffplayArg
    .Render(c => c.WithFFplayBinaryPath("path to ffplay"))//or default ffplay from PATH
    .ExecuteAsync(cancellationToken);//until the window is closed, cancel kills ffplay
```
A graph mixing audio and video (ex: `showwaves`) must be the input itself:
`new VideoFileInput("testsrc[out0];sine[out1]").Format(DemuxingFileFormat.lavfi)`  
ffplay can exit with 0 even if a filter is wrong, check `playResult.LogDatas`.  

----------------------------------------
+ Option/Flag not found?  

We can extend for `FFmpegArg`, `Filter`, `Input`, `Output`, `AVStream` by extension.  

`.SetOption("your option","option value")`  
`.SetOptionRange("your option", val, min, max)`  
`.SetFlag("your flag")`  

+ Filter not found?  

We can write new Filter class, so much example in `FFmpegArgs.Filters`  

Pull request or request missing feature are welcome.  
Please write commit messages in **English** following the [commit convention](docs/COMMIT_CONVENTION.md).

----------------------------------------
Numbers and enums are always written culture-independently, so FFmpegArgs works on non-English locales.  
One exception: a string you interpolate yourself, ex `$"if(gt(t,1),{0.5})"`, is formatted by C# with the current culture (`0,5` on `vi-VN`).
Use `FormattableString.Invariant($"...")`, or swap the culture in one of two ways  
```csharp
public class CultureScope : IDisposable
{
    private readonly CultureInfo _oldCulture;
    public CultureScope(CultureInfo? culture = null)
    {
        _oldCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = culture ?? new("en-US");
    }
    public void Dispose() 
    { 
        CultureInfo.CurrentCulture = _oldCulture; 
    }
}
void Work()//or async Task/void WorkAsync()
{
    //prepare data can be affected by Culture
    using var culScope = new CultureScope()
    //FFmpegArgs code
}
```
```csharp
async Task WorkAsync()//or async void WorkAsync()
{
    //prepare data can be affected by Culture
    CultureInfo.CurrentCulture = new ("en-US");
    //FFmpegArgs code
   //When exit this "task", It automatically returns to the old Culture through
}
```
[#8](https://github.com/tqk2811/FFmpegArgs/pull/8#issuecomment-3507839616)

----------------------------------------
Recommend namespace 
```csharp
using FFmpegArgs;
using FFmpegArgs.Cores;
using FFmpegArgs.Cores.Enums;
using FFmpegArgs.Cores.Exceptions;
using FFmpegArgs.Cores.Inputs;
using FFmpegArgs.Cores.Filters;
using FFmpegArgs.Cores.Interfaces;
using FFmpegArgs.Cores.Maps;
using FFmpegArgs.Cores.Streams;

using FFmpegArgs.Codec.Encoders.Images;
using FFmpegArgs.Codec.Encoders.Audios;
using FFmpegArgs.Codec.Decoders.Images;
using FFmpegArgs.Codec.Decoders.Audios;
using FFmpegArgs.Codec.Interfaces;

using FFmpegArgs.Filters;
using FFmpegArgs.Filters.Exceptions;
using FFmpegArgs.Filters.Attributes;
using FFmpegArgs.Filters.Expressions;

using FFmpegArgs.Filters.AudioFilters;
using FFmpegArgs.Filters.VideoFilters;
using FFmpegArgs.Filters.Multimedia;
using FFmpegArgs.Filters.VideoSources;
using FFmpegArgs.Filters.AudioSources;
//using FFmpegArgs.Filters.Generated;

using FFmpegArgs.Executes;
using FFmpegArgs.Inputs;
using FFmpegArgs.Outputs;

```
________________________________________

# Release
All packages share one version, taken from the tag (except hotfixes, see below). On a commit of `master`:
```
git tag v3.0.0
git push origin v3.0.0
```
[release.yml](.github/workflows/release.yml) runs the tests, packs, creates the GitHub Release and publishes to nuget.org
with Trusted Publishing (no API key). Builds without a tag have version `0.0.0-dev`.

Write the release notes before tagging, in `docs/release-notes/<tag>.md` (such as [v3.0.0.md](docs/release-notes/v3.0.0.md)). Without
that file GitHub generates the notes, which only list merged pull requests.

To publish an urgent fix of a single package, put the package id in front of the version:
```
git tag FFmpegArgs.Codec/v2.3.1
git push origin FFmpegArgs.Codec/v2.3.1
```
- Only PATCH may be raised, starting from the last common release. The `FFmpegArgs.*` dependencies of the package stay at
  that common release.
- The release fails if a dependency of the package has changed since the common release: release every package instead.
- The hotfix contains everything that changed in the package since then, and must stay compatible with the packages using it.
- NuGet picks the lowest matching version, so projects that get the package through another one must reference the hotfix
  directly.
- The next common release must be higher than every hotfix.
- Only the packages of `Get-PackageIds` in [FunctionModule.psm1](src/FunctionModule.psm1) can be released.
- If a release fails before anything is on nuget.org, delete its tag before trying again.
________________________________________

# LICENCE  
MIT
