/** User-facing authentication messages; never expose Firebase's technical error text. */
export function friendlyAuthError(error: unknown, lang: 'ar' | 'en'): string {
  const code = (error as { code?: string } | null)?.code;
  const messages: Record<string, [string, string]> = {
    'auth/email-already-in-use': ['هذا البريد مستخدم بالفعل. سجّل الدخول أو استعد كلمة المرور.', 'This email is already in use. Sign in or reset your password.'],
    'auth/invalid-email': ['يرجى إدخال بريد إلكتروني صحيح.', 'Enter a valid email address.'],
    'auth/weak-password': ['كلمة المرور ضعيفة. استخدم ثمانية أحرف على الأقل، منها حرف ورقم.', 'Password is too weak. Use at least eight characters including a letter and a number.'],
    'auth/invalid-credential': ['البريد الإلكتروني أو كلمة المرور غير صحيحة.', 'The email or password is incorrect.'],
    'auth/wrong-password': ['البريد الإلكتروني أو كلمة المرور غير صحيحة.', 'The email or password is incorrect.'],
    'auth/user-not-found': ['البريد الإلكتروني أو كلمة المرور غير صحيحة.', 'The email or password is incorrect.'],
    'auth/user-disabled': ['هذا الحساب معطّل. تواصل مع الدعم.', 'This account is disabled. Contact support.'],
    'auth/too-many-requests': ['محاولات كثيرة. حاول مرة أخرى لاحقًا.', 'Too many attempts. Please try again later.'],
    'auth/network-request-failed': ['تعذّر الاتصال. تحقق من الإنترنت وحاول مجددًا.', 'Connection failed. Check your internet and try again.'],
    'auth/operation-not-allowed': ['طريقة الدخول غير مفعّلة. تواصل مع إدارة الموقع.', 'This sign-in method is not enabled. Contact the site administrator.'],
    'auth/unauthorized-domain': ['نطاق الموقع غير مصرح به للدخول. تواصل مع إدارة الموقع.', 'This domain is not authorized for sign-in. Contact the site administrator.'],
    'kujuk/verification-sent': ['البريد غير مؤكد. أُرسل رابط تأكيد جديد؛ افتحه ثم سجّل الدخول.', 'Your email is not verified. A new verification link was sent; open it and sign in again.'],
    'kujuk/verification-failed': ['أُنشئ الحساب لكن تعذّر إرسال التأكيد. حاول تسجيل الدخول لإعادة إرسال الرابط.', 'The account exists, but verification could not be sent. Sign in to retry sending it.'],
  };
  const status = (error as { status?: number } | null)?.status;
  if (!code && status === 409) return lang === 'ar' ? 'هذا البريد مستخدم بالفعل أو مرتبط بحساب آخر.' : 'This email is already in use or belongs to another account.';
  if (!code && status === 401) return lang === 'ar' ? 'البريد الإلكتروني أو كلمة المرور غير صحيحة.' : 'The email or password is incorrect.';
  const message = messages[code ?? ''];
  if (message) return message[lang === 'ar' ? 0 : 1];
  return lang === 'ar' ? 'تعذّر إكمال الطلب. تحقق من البيانات وحاول مجددًا.' : 'Unable to complete the request. Check your details and try again.';
}

export function validRegistrationPassword(password: string): boolean {
  return password.length >= 8 && /[A-Za-z]/.test(password) && /[0-9]/.test(password);
}
