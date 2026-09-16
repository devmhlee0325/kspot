# K-SPOT

## 프로젝트 소개

현미경 측정 데이터에서 미세플라스틱의 재질과 크기를 분석하는 Windows 프로그램입니다. 검출된 입자를 이미지에서 확인하고, 시료별 통계와 보고서를 만들 수 있습니다.

연구자가 시료를 등록하고 FT-IR 현미경의 측정 파일을 불러오면, 입자 분류부터 결과 확인과 보고서 작성까지 이어서 작업할 수 있습니다. 분석 프로그램 외에 라이선스 발급 도구와 온라인 인증 API를 함께 관리합니다.

분석 모듈 일부는 컴파일된 Python 확장 파일로 배포됩니다. 모델·실행 파일과 실제 시료 DB는 이 저장소에 포함하지 않았습니다.

## 개발환경

| 구분 | 내용 |
|---|---|
| 운영체제 | Windows |
| 개발·빌드 | Visual Studio / MSBuild, .NET Framework 4.7.2 |
| 분석 실행 환경 | Python 3.11 계열, 앱에 포함하는 Python 런타임 |
| 별도 준비 | DevExpress 21.2, 분석 모듈·학습 모델, 시료 DB. 인증 서버는 PostgreSQL 설정 필요 |

## 기술스택

| 구분 | 내용 |
|---|---|
| 화면·보고서 | C# WinForms, DevExpress |
| 분석 연동 | Python.NET, Python.Included, PyTorch 기반 분류 모듈 |
| 이미지·수치 처리 | OpenCvSharp, MathNet.Numerics |
| 데이터·인증 | SQLite, ASP.NET Web API, Dapper, PostgreSQL |

## 주요기능

- 측정 파일을 불러와 AI로 입자의 재질을 분류하고 위치·크기를 측정합니다.
- 이미지에서 입자를 선택하면 해당 지점의 스펙트럼을 함께 볼 수 있습니다.
- 분석 결과를 수정하고 재질별·크기별 분포를 확인해 보고서로 내보냅니다.
- 프로젝트와 시료별 분석 이력을 관리합니다. 라이선스 발급 도구와 인증 서버도 포함합니다.

### 화면

프로젝트별 분석 현황과 입자 분포

![프로젝트별 분석 현황과 입자 분포](docs/main-dashboard.png)

검출 입자와 재질별 분석 결과

![검출 입자와 재질별 분석 결과](docs/ai-result.png)

측정 이미지와 선택한 지점의 스펙트럼

![측정 이미지와 선택한 지점의 스펙트럼](docs/image-spectrum.png)

<details>
<summary>화면 더 보기</summary>

![분석 과정](docs/flowchart.jpg)

![입자 크기 분포](docs/histogram.png)

![라이선스 관리](docs/license-dashboard.png)

![분석 보고서](docs/report.png)

![시료 목록](docs/sample-list.png)

![영역 확대](docs/zoom-step1.png)

![확대 영역 상세](docs/zoom-step2.png)

</details>

## 아키텍처

화면(View)과 화면 동작(Presenter), 데이터 조회(Model)를 나눠 구성했습니다. C#에서 Python 분석 모듈을 호출하고 결과를 받아 입자 목록과 차트에 반영합니다. 이미지 확대·선택은 OpenCV 관련 헬퍼가 처리하며, 라이선스 인증은 분석 데이터 저장과 별도 경로로 동작합니다.

```mermaid
flowchart LR
    U["시료 등록·결과 화면"] --> P["Presenter"]
    P --> Y["Python.NET · 분석 모듈"]
    Y --> M["분류 모델 · 입자 측정"]
    P <--> D[("SQLite")]
    M --> R["입자 목록 · 통계 · 보고서"]
    U --> L["라이선스 인증 API"]
    T["라이선스 발급 도구"] --> L
    L --> G[("PostgreSQL")]
```

| 구분 | 내용 |
|---|---|
| `KSPOT/KSPOT/KSPOT/Views` | 시료, 스펙트럼, 분석 결과 화면 |
| `KSPOT/KSPOT/KSPOT/Presenters` | 화면 이벤트와 분석 작업 연결 |
| `KSPOT/KSPOT/KSPOT/Helpers` | Python 실행, 이미지 좌표 처리, DB·인증 연동 |
| `KSPOT API/KSPOT_API` | 인증 API |
| `kspot_license/KSPOT_LICENSE` | 라이선스 발급·관리 프로그램 |

## 앞으로의 과제

코드와 보관 자료를 검토하며 정리한 개선 과제입니다.

- 분석 모듈과 모델 버전을 결과에 함께 기록해, 같은 시료를 다시 분석할 때 조건을 비교할 수 있도록 정리합니다.
- 영역 확대·좌표 선택·입자 수정처럼 화면과 분석 좌표가 함께 바뀌는 동작의 회귀 테스트를 보강합니다.
- 장시간 분석의 취소·실패·재시도 상태와 라이선스 만료 안내를 일관되게 다듬습니다.

저장소에 포함된 소스와 실행 준비 범위는 [소스 보관 안내](SOURCE-NOTES.md)에 정리했습니다.
