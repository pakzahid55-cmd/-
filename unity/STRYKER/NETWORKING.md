# STRYKER online milestone

المشروع الحالي يحتوي على `NetworkSession` كواجهة اتصال منفصلة عن اللعب المحلي. الحد المضبوط هو **50 لاعبًا**، لكن هذا لا يعني أن الأونلاين مكتمل.

## الحالة الحالية

- `START LOCAL` يعمل بمنطق اللعب المحلي ضد البوتات.
- زر `ONLINE` يفتح شاشة Host/Join وحالة الاتصال.
- بدون Photon SDK تظهر رسالة واضحة: `PHOTON SDK REQUIRED`؛ لا تتم محاكاة اتصال وهمي.
- بعد تفعيل Fusion تظهر حالة الجلسة فقط. **مزامنة الأفاتار، spawn، input authority، authoritative damage والـ zone ما زالت مراحل لاحقة.**

## إعداد Photon Fusion 2

1. أنشئ حساب Photon وأعد تطبيق Fusion 2 من لوحة Photon Dashboard.
2. نزّل حزمة Fusion 2 SDK المتوافقة مع Unity 2022.3 من صفحة SDK الرسمية.
3. في Unity اختر `Assets > Import Package > Custom Package` واستورد الحزمة.
4. أدخل Fusion App ID في Fusion Hub داخل Unity. لا تضع App ID أو مفاتيحك في Git.
5. تأكد أن Asset Serialization هو `Force Text`.
6. أضف الرمز `STRYKER_PHOTON_FUSION` إلى Scripting Define Symbols فقط بعد استيراد الحزمة.
7. افتح المشروع وأعد ترجمة الـ scripts؛ ستصبح مسارات `GameMode.Host` و`GameMode.Client` نشطة في `NetworkSession`.

## ما يجب تنفيذه بعد ذلك

- إنشاء NetworkObject prefab للشخصية وربطه بـ `CharacterDefinition` والصور المعتمدة.
- Spawn عند `OnPlayerJoined` وتعيين Input Authority لكل لاعب.
- إدخال حركة/إطلاق من `OnInput` وعدم الثقة ببيانات العميل للدمار.
- محاكاة authoritative للـ zone والـ loot والنتائج مع حد أقصى 50 لاعبًا.
- Area of Interest وتحسين Android قبل اختبار 50 عميلًا.

لا يوجد guarantee بـ FPS ثابت على كل أجهزة Android.
