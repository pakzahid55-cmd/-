import { test } from 'node:test';
import assert from 'node:assert/strict';

// Tests the environment gate without reaching a live project.
test('KUJUK does not fall back to a hardcoded Firebase project', async () => {
  for (const key of Object.keys(process.env)) if (key.startsWith('NEXT_PUBLIC_FIREBASE_')) delete process.env[key];
  const firebase = await import('./firebase');
  assert.equal(firebase.firebaseEnabled, false);
  assert.throws(firebase.firebaseApp, /not been configured/);
});

test('authentication feedback is localized and does not leak provider errors', async () => {
  const { friendlyAuthError, validRegistrationPassword } = await import('./auth-errors');
  assert.match(friendlyAuthError({ code: 'auth/email-already-in-use' }, 'en'), /already in use/);
  assert.match(friendlyAuthError({ code: 'auth/operation-not-allowed' }, 'ar'), /غير مفعّلة/);
  assert.match(friendlyAuthError({ code: 'kujuk/verification-sent' }, 'en'), /verification link/);
  assert.doesNotMatch(friendlyAuthError(new Error('internal secret'), 'en'), /internal secret/);
  assert.equal(validRegistrationPassword('abcdefgh'), false);
  assert.equal(validRegistrationPassword('12345678'), false);
  assert.equal(validRegistrationPassword('abc12345'), true);
});
