# STRYKER — Unity Android project

مشروع Unity أولي للـ STRYKER Battle Royale. نسخة Phase 01 الحالية أساس عمل للـوبي ومنطقة الانتظار، **وليست اللعبة النهائية ولا نسخة أونلاين مكتملة**.

## Phase 01 — Main Lobby and Waiting Area

- `Assets/STRYKER/Phase01/Scenes/MainLobby.unity`: بيئة 3D إجرائية، عرض الشخصية، كاميرا تفاعلية، وواجهة تنقل.
- `Assets/STRYKER/Phase01/Scenes/WaitingArea.unity`: بيئة انتظار 3D، حركة وجري وقفز، كاميرا، وواجهة حالة.
- يتم إضافة المشهدين إلى Build Settings، مع الإبقاء على `Assets/Scenes/Main.unity` لمباراة البوتات المحلية القديمة.
- المواد والـtextures الأصلية في `Assets/STRYKER/Phase01/Resources/`.
- Scripts modular في `Assets/STRYKER/Phase01/Scripts/`.

### التشغيل في Unity

1. ثبّت **Unity 2022.3.45f1** مع URP 14.0.11 ودعم Android Build Support.
2. افتح مجلد `unity/STRYKER` من Unity Hub واترك الاستيراد يكتمل.
3. افتح `MainLobby.unity` واضغط Play. البيئة والواجهة تُنشآن عند تشغيل المشهد.
4. اضغط **START** لاختيار SOLO أو DUO أو SQUAD.
5. **LOCAL WAITING PREVIEW** يفتح منطقة الانتظار بمعاينة محلية واضحة. زر **CONFIRM / MATCHMAKE** لا يدّعي نجاح الاتصال عند غياب Fusion.
6. في منطقة الانتظار: WASD/الأسهم للحركة، Shift للجري، Space للقفز، والسحب من الجهة اليمنى لتدوير الكاميرا. أزرار JUMP وRUN وINSPECT وREADY متاحة أيضًا.

## Controls in the original local match

- **PC:** WASD أو الأسهم للحركة، Shift للجري، الفأرة للتصويب والإطلاق، `R` لإعادة التعبئة، `H` للعلاج، `Esc` للإيقاف.
- **Android:** لمس يسار الشاشة للحركة، وسحب يمين الشاشة للتصويب والإطلاق. أزرار `FIRE` و`R` و`+` و`II` متاحة على الشاشة.

## ما تم تنفيذه في Phase 01

- بيئة 3D حقيقية إجرائية: ساحة، مبانٍ، برج STRYKER، علامات بنية، نخيل، ماء، شاشات، أفق مدينة، سحاب وإضاءة.
- عرض كامل الجسم لـKAIDEN وLIANA وبقية الشخصيات المحفوظة، مع دوران وفحص وتنفس وحركة idle بسيطة وسلاح مربوط بمقبض الذراع.
- واجهة uGUI متجاوبة مع الأشرطة العلوية والجانبية والسفلية وزر START ونافذة اختيار النمط.
- منطقة انتظار مستقلة مع CharacterController وحركة محلية وLOD وObject Pooling لنماذج اللاعبين البعيدين.
- نقاط تكامل صريحة للخدمات الخلفية؛ لا يتم إنشاء لاعبين عن بُعد أو تقديم المعاينة المحلية كأنها matchmaking.

## Original local match — preserved

- لوبي لاختيار Kaiden، Liana، Zack، Maya، وRay مع صور العرض الكامل وخلفية جزيرة أصلية.
- مباراة محلية ضد 11 بوت مع حركة، تصويب، إطلاق، إعادة تعبئة، علاج، صحة، دمار، منطقة أمان متقلصة وخريطة مصغرة.
- شاشة pause وشاشة نتيجة مع إعادة المباراة أو العودة للوبي.
- URP 14 وإعدادات Android الأساسية ومعرّف التطبيق `com.strykers.game`.
- واجهة `ONLINE` و`NetworkSession` كطبقة Host/Join منفصلة بحد 50 لاعبًا؛ هذه ليست مزامنة أونلاين مكتملة.

## حدود واضحة — Phase 01 غير مكتمل

- لم تتوفر Unity أو .NET/Mono أو Java في بيئة العمل، لذلك **لم يُترجم المشروع، ولم يُشغّل Play Mode، ولم يُبنَ APK** بعد.
- النماذج حالية إجرائية مؤقتة وليست نماذج FBX متحركة احترافية. التحقق البصري من الأزياء والوجه والسلاح والزمون مطلوب داخل Unity.
- لا يوجد مزوّد Photon Fusion حقيقي أو App ID أو مزامنة أفاتار أو matchmaking فعلي. واجهة الشبكة والـbridge ليست شبكة مكتملة.
- Occlusion Areas مضافة كنقطة تكامل، لكن baking Occlusion Culling لم يُنفذ بعد.
- لم يُقِس أحد ثبات 60 FPS على أجهزة Android.
- التفاصيل والفحوص والملفات الناقصة في [`PHASE01_REPORT.md`](./PHASE01_REPORT.md).

## الشبكة

انظر [`NETWORKING.md`](./NETWORKING.md) لإعداد Photon Fusion. لا يوجد اتصال أونلاين أو دعم محقق لـ50 لاعبًا حتى يكتمل المزوّد وتنفيذ Spawn ومزامنة الحالة authoritative.

## الأصول المعتمدة

الصور في `Assets/STRYKER/Resources/Portraits/` مستمدة من الصور المعتمدة في `battle-royale/art/` ومن ورقة الشخصيات الأصلية للمستخدم. خلفية `Resources/Lobby/lobby_background.jpg` أصلية ومولدة للمشروع. لا تُستبدل هذه الشخصيات أو ألوانها بدون قرار واضح من المستخدم.
