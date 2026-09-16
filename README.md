# K-SPOT

현미경 측정 데이터에서 미세플라스틱의 재질과 크기를 분석하는 Windows 프로그램입니다. 검출된 입자를 이미지에서 확인하고, 시료별 통계와 보고서를 만들 수 있습니다.

## 주요 기능

- 측정 파일을 불러와 AI로 입자의 재질을 분류하고 위치·크기를 측정합니다.
- 이미지에서 입자를 선택하면 해당 지점의 스펙트럼을 함께 볼 수 있습니다.
- 분석 결과를 수정하고 재질별·크기별 분포를 확인해 보고서로 내보냅니다.
- 프로젝트와 시료별 분석 이력을 관리합니다. 라이선스 발급 도구와 인증 서버도 포함합니다.

## 화면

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

## 기술 스택

C# · WinForms · DevExpress · Python · PyTorch · OpenCV · SQLite

라이선스 서버: ASP.NET Web API · PostgreSQL
