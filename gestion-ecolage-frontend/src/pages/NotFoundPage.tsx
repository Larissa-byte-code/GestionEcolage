import { Link } from "react-router-dom";
import { Compass } from "lucide-react";
import { Button, EmptyState } from "@/components/ui";

export default function NotFoundPage() {
  return (
    <EmptyState
      icon={Compass}
      title="Page introuvable"
      description="Cette page n'existe pas ou a été déplacée."
      action={
        <Link to="/">
          <Button>Retour au tableau de bord</Button>
        </Link>
      }
    />
  );
}
