import { useState, type FormEvent } from "react";
import { Navigate, useLocation, useNavigate } from "react-router-dom";
import { Eye, EyeOff, GraduationCap, Lock, Mail, ShieldCheck, Smartphone, Wallet } from "lucide-react";
import { toast } from "sonner";
import { useAuth } from "@/auth/AuthContext";
import { getErrorMessage } from "@/lib/http";
import { Button, ErrorBox } from "@/components/ui";

export default function LoginPage() {
  const { login, isAuthenticated } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const [email, setEmail] = useState("");
  const [motDePasse, setMotDePasse] = useState("");
  const [show, setShow] = useState(false);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  if (isAuthenticated) return <Navigate to="/" replace />;

  const onSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);
    setLoading(true);
    try {
      const u = await login(email.trim(), motDePasse);
      toast.success(`Bienvenue, ${u.nomComplet}`);
      const from = (location.state as { from?: { pathname: string } })?.from?.pathname ?? "/";
      navigate(from, { replace: true });
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="grid min-h-screen lg:grid-cols-2">
      {/* Panneau visuel */}
      <div className="relative hidden overflow-hidden bg-navy-950 lg:flex lg:flex-col lg:justify-between lg:p-12">
        <div className="pointer-events-none absolute -right-32 -top-32 size-[28rem] rounded-full bg-navy-700/40 blur-3xl" />
        <div className="pointer-events-none absolute -bottom-40 -left-20 size-[26rem] rounded-full bg-gold-500/15 blur-3xl" />
        <div
          className="pointer-events-none absolute inset-0 opacity-[0.07]"
          style={{
            backgroundImage: "radial-gradient(circle at 1px 1px, white 1px, transparent 0)",
            backgroundSize: "28px 28px",
          }}
        />

        <div className="relative flex items-center gap-3">
          <div className="flex size-11 items-center justify-center rounded-xl bg-gradient-to-br from-gold-300 to-gold-500 text-navy-950">
            <GraduationCap className="size-6" />
          </div>
          <span className="text-xl font-extrabold tracking-tight text-white">GestionEcolage</span>
        </div>

        <div className="relative max-w-md">
          <h1 className="text-4xl font-extrabold leading-tight tracking-tight text-white">
            L'écolage de votre école, <span className="text-gold-400">clair et maîtrisé.</span>
          </h1>
          <p className="mt-4 text-navy-200">
            Inscriptions, mensualités, reçus et états financiers — au même endroit, pour la Direction, le Secrétariat et
            la Caisse.
          </p>
          <div className="mt-10 space-y-4">
            {[
              { icon: Wallet, t: "Paiements en Espèces & Mobile Money" },
              { icon: Smartphone, t: "Reçus PDF en double exemplaire" },
              { icon: ShieldCheck, t: "Accès par rôle et journal d'audit" },
            ].map(({ icon: I, t }) => (
              <div key={t} className="flex items-center gap-3 text-sm text-navy-100">
                <div className="flex size-9 items-center justify-center rounded-lg bg-white/10 text-gold-400">
                  <I className="size-4" />
                </div>
                {t}
              </div>
            ))}
          </div>
        </div>

        <p className="relative text-xs text-navy-400">© {new Date().getFullYear()} GestionEcolage · Madagascar</p>
      </div>

      {/* Formulaire */}
      <div className="flex items-center justify-center bg-white px-6 py-12">
        <form onSubmit={onSubmit} className="w-full max-w-sm">
          <div className="mb-8 lg:hidden">
            <div className="flex size-12 items-center justify-center rounded-xl bg-navy-950 text-gold-400">
              <GraduationCap className="size-6" />
            </div>
          </div>
          <h2 className="text-2xl font-bold tracking-tight text-navy-950">Connexion</h2>
          <p className="mt-1 text-sm text-slate-500">Accède à ton espace avec tes identifiants.</p>

          <div className="mt-8 space-y-4">
            <label className="block">
              <span className="label">Email</span>
              <div className="relative">
                <Mail className="pointer-events-none absolute left-3.5 top-1/2 size-4 -translate-y-1/2 text-slate-400" />
                <input
                  type="email"
                  required
                  autoFocus
                  className="input pl-10"
                  placeholder="direction@ecole.mg"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                />
              </div>
            </label>
            <label className="block">
              <span className="label">Mot de passe</span>
              <div className="relative">
                <Lock className="pointer-events-none absolute left-3.5 top-1/2 size-4 -translate-y-1/2 text-slate-400" />
                <input
                  type={show ? "text" : "password"}
                  required
                  className="input px-10"
                  placeholder="••••••••"
                  value={motDePasse}
                  onChange={(e) => setMotDePasse(e.target.value)}
                />
                <button
                  type="button"
                  onClick={() => setShow((s) => !s)}
                  className="absolute right-3 top-1/2 -translate-y-1/2 text-slate-400 hover:text-navy-700"
                >
                  {show ? <EyeOff className="size-4" /> : <Eye className="size-4" />}
                </button>
              </div>
            </label>

            {error && <ErrorBox message={error} />}

            <Button type="submit" loading={loading} className="w-full py-3">
              Se connecter
            </Button>
          </div>
        </form>
      </div>
    </div>
  );
}
