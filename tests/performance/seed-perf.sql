-- Load-test data: 500 extra students (P0000001 to P0000500), all enrolled on the demo module,
-- each with a Not Recorded record for the demo lab (session 2). Password: DemoPass1!
-- Safe to run again: it first removes what an earlier run created. Run only on the perf database.

BEGIN;

DELETE FROM attendance_history WHERE record_id IN
  (SELECT r.record_id FROM attendance_record r JOIN app_user u ON u.user_id = r.student_user_id WHERE u.university_id LIKE 'P%');
DELETE FROM registration_attempt WHERE record_id IN
  (SELECT r.record_id FROM attendance_record r JOIN app_user u ON u.user_id = r.student_user_id WHERE u.university_id LIKE 'P%');
DELETE FROM attendance_record WHERE student_user_id IN (SELECT user_id FROM app_user WHERE university_id LIKE 'P%');
DELETE FROM enrolment WHERE student_user_id IN (SELECT user_id FROM app_user WHERE university_id LIKE 'P%');
DELETE FROM user_role WHERE user_id IN (SELECT user_id FROM app_user WHERE university_id LIKE 'P%');
DELETE FROM app_user WHERE university_id LIKE 'P%';

INSERT INTO app_user (university_id, display_name, password_hash, created_at)
SELECT 'P' || lpad(n::text, 7, '0'), 'Perf Student ' || n,
       (SELECT password_hash FROM app_user WHERE university_id = 'S1000001'), now()
FROM generate_series(1, 500) AS n;

INSERT INTO user_role (user_id, role_id)
SELECT user_id, 1 FROM app_user WHERE university_id LIKE 'P%';

INSERT INTO enrolment (student_user_id, occurrence_id)
SELECT user_id, 1 FROM app_user WHERE university_id LIKE 'P%';

-- status 6 = NotRecorded, source 3 = SystemAutoAbsence (as OpenSessionAsync creates them)
INSERT INTO attendance_record (student_user_id, session_id, status_id, source_id, created_at, updated_at)
SELECT user_id, 2, 6, 3, now(), now() FROM app_user WHERE university_id LIKE 'P%';

COMMIT;
