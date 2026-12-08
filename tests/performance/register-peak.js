// 9 AM peak: every student in a large lecture signs in, registers, then checks their attendance.
// Pass mark (NFR02): 95% of requests under 2 seconds.
import http from 'k6/http';
import { check } from 'k6';
import exec from 'k6/execution';

const BASE = __ENV.BASE_URL || 'http://localhost:5283/api';
const SESSION_ID = 2;
const JSON_HEADERS = { 'Content-Type': 'application/json' };

export const options = {
  scenarios: {
    nine_am_peak: {
      executor: 'shared-iterations',
      vus: 100,          // 100 students acting at the same moment
      iterations: 500,   // 500 students in total, each used once
      maxDuration: '5m',
    },
  },
  thresholds: {
    http_req_duration: ['p(95)<2000'],
    // One line per request type, so the summary shows which one is slow
    'http_req_duration{name:login}': ['p(95)<2000'],
    'http_req_duration{name:register}': ['p(95)<2000'],
    'http_req_duration{name:module attendance}': ['p(95)<2000'],
    checks: ['rate>0.99'],
  },
};

export default function () {
  // Each iteration is a different seeded student: P0000001 to P0000500
  const n = exec.scenario.iterationInTest + 1;
  const universityId = 'P' + String(n).padStart(7, '0');

  const login = http.post(
    `${BASE}/auth/login`,
    JSON.stringify({ universityId, password: 'DemoPass1!' }),
    { headers: JSON_HEADERS, tags: { name: 'login' } },
  );
  const signedIn = check(login, { 'login 200': r => r.status === 200 });
  if (!signedIn) {
    return; // no token, so the next two requests would only measure 401s
  }

  const authHeaders = { ...JSON_HEADERS, Authorization: `Bearer ${login.json('token')}` };

  // The demo room's coordinates, so every registration is inside the radius
  const register = http.post(
    `${BASE}/sessions/${SESSION_ID}/attendance`,
    JSON.stringify({ latitude: 53.3790, longitude: -1.4660 }),
    { headers: authHeaders, tags: { name: 'register' } },
  );
  check(register, {
    'register 200': r => r.status === 200,
    'register succeeded': r => r.status === 200 && r.json('succeeded') === true,
  });

  const attendance = http.get(`${BASE}/occurrences/1/attendance`, {
    headers: authHeaders,
    tags: { name: 'module attendance' },
  });
  check(attendance, { 'module attendance 200': r => r.status === 200 });
}
