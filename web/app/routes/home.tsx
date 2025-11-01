import type { Route } from "./+types/home";
import { Welcome } from "../welcome/welcome";

export function meta({}: Route.MetaArgs) {
  return [
    { title: "Gold price" },
    { name: "description", content: "Welcome to Gold price!" },
  ];
}

export default function Home() {
  return <Welcome />;
}
