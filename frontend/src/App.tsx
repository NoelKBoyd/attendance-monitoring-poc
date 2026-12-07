import { Navigate, Route, Routes } from 'react-router'
import { RequireRole } from './auth/RequireRole'
import { ChangeStatusPage } from './pages/ChangeStatusPage'
import { HistoryPage } from './pages/HistoryPage'
import { LoginPage } from './pages/LoginPage'
import { ModuleAttendancePage } from './pages/ModuleAttendancePage'
import { RegisterAttendancePage } from './pages/RegisterAttendancePage'
import { SessionRegisterPage } from './pages/SessionRegisterPage'
import { TutorSessionsPage } from './pages/TutorSessionsPage'

export default function App() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />

      <Route path="/register" element={<RequireRole role="Student"><RegisterAttendancePage /></RequireRole>} />
      <Route path="/attendance" element={<RequireRole role="Student"><ModuleAttendancePage /></RequireRole>} />

      <Route path="/tutor/sessions" element={<RequireRole role="Tutor"><TutorSessionsPage /></RequireRole>} />
      <Route path="/tutor/sessions/:sessionId" element={<RequireRole role="Tutor"><SessionRegisterPage /></RequireRole>} />
      <Route path="/tutor/records/:recordId/change" element={<RequireRole role="Tutor"><ChangeStatusPage /></RequireRole>} />
      <Route path="/tutor/records/:recordId/history" element={<RequireRole role="Tutor"><HistoryPage /></RequireRole>} />

      <Route path="*" element={<Navigate to="/login" replace />} />
    </Routes>
  )
}
