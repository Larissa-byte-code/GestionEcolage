import { Route, Routes } from "react-router-dom";
import { RequireAuth, RequireRole } from "@/auth/guards";
import AppLayout from "@/layouts/AppLayout";
import LoginPage from "@/pages/LoginPage";
import DashboardPage from "@/pages/DashboardPage";
import SituationPage from "@/pages/SituationPage";
import ElevesPage from "@/pages/ElevesPage";
import ParentsPage from "@/pages/ParentsPage";
import ClassesPage from "@/pages/ClassesPage";
import InscriptionsPage from "@/pages/InscriptionsPage";
import ImportPage from "@/pages/ImportPage";
import PaiementsPage from "@/pages/PaiementsPage";
import ImpayesPage from "@/pages/ImpayesPage";
import EncaissementsPage from "@/pages/EncaissementsPage";
import AnneesPage from "@/pages/AnneesPage";
import TarifsPage from "@/pages/TarifsPage";
import UtilisateursPage from "@/pages/UtilisateursPage";
import AuditPage from "@/pages/AuditPage";
import NotFoundPage from "@/pages/NotFoundPage";

export default function App() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route element={<RequireAuth />}>
        <Route element={<AppLayout />}>
          <Route index element={<DashboardPage />} />
          <Route path="situation" element={<SituationPage />} />
          <Route path="paiements" element={<PaiementsPage />} />
          <Route path="impayes" element={<ImpayesPage />} />

          <Route element={<RequireRole roles={["Direction", "Secretariat"]} />}>
            <Route path="eleves" element={<ElevesPage />} />
            <Route path="parents" element={<ParentsPage />} />
            <Route path="classes" element={<ClassesPage />} />
            <Route path="inscriptions" element={<InscriptionsPage />} />
            <Route path="import" element={<ImportPage />} />
          </Route>

          <Route element={<RequireRole roles={["Direction", "Caissier"]} />}>
            <Route path="encaissements" element={<EncaissementsPage />} />
          </Route>

          <Route element={<RequireRole roles={["Direction"]} />}>
            <Route path="annees" element={<AnneesPage />} />
            <Route path="tarifs" element={<TarifsPage />} />
            <Route path="utilisateurs" element={<UtilisateursPage />} />
            <Route path="audit" element={<AuditPage />} />
          </Route>

          <Route path="*" element={<NotFoundPage />} />
        </Route>
      </Route>
    </Routes>
  );
}
