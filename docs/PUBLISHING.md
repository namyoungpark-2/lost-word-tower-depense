# 배포 체크리스트

## 필수 수정

1. `app.json`의 앱 이름, slug, bundle id, package name 수정
2. 실제 브랜드 아이콘/스플래시 교체
3. 개인정보 처리방침 URL 준비
4. 스토어 스크린샷/설명문 작성
5. 연령 등급, 광고 포함 여부, 데이터 수집 여부 점검

## Android

- `eas build --profile production --platform android`
- Google Play Console 앱 생성
- AAB 업로드
- 내부 테스트 → 클로즈드 테스트 → 프로덕션 순서 권장

## iOS

- `eas build --profile production --platform ios`
- App Store Connect 앱 생성
- TestFlight 내부/외부 테스트
- 앱 심사 제출

## 권장 추가 작업

- 크래시 리포팅(Sentry/Firebase Crashlytics)
- 원격 로그 레벨 제어
- 분석 이벤트 설계
- 튜토리얼/초기 온보딩
- 기기별 성능 테스트
