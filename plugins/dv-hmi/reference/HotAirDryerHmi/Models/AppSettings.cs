using System.Text.Json;

namespace HotAirDryerHmi.Models;

/// <summary>
/// 이 설치본이 어떻게 도는지 (프로그램 폴더의 appsettings.json, 읽기 전용). 개발자가 정하고 장비에는 배포 창에서 정해 보낸다.
/// 앱 화면에서는 바꾸지 않는다 — 사용자가 바꾸는 운전 설정은 Setting (사용자 데이터 폴더의 setting.json).
/// </summary>
public class AppSettings
{
    public static string FilePath => Path.Combine(AppContext.BaseDirectory, "appsettings.json");

    /// <summary>프로그램 안의 가상 장비(시뮬레이터)에 붙는다. 꺼져 있으면 Setting 의 실제 장치 주소로 통신한다</summary>
    public bool Simulation { get; set; }
    /// <summary>터치 장비: 켜면 그래픽 칩(GLES)으로 그리고, 끄면 창을 만들기 전에 소프트웨어 그래픽(Mesa)으로 바꾼다 — GLES 3.0 이 없는 보드(라즈베리파이 3 이하)용</summary>
    public bool GpuUse { get; set; } = true;

    /// <summary>읽는다. 없거나 깨졌으면 예외 (기본값으로 대신해 실제 장비에 붙지 않도록)</summary>
    public static AppSettings Load()
    {
        if (!File.Exists(FilePath)) throw new FileNotFoundException("appsettings.json is missing", FilePath);
        return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? throw new InvalidDataException("appsettings.json is empty");
    }
}
