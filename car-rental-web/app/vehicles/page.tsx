"use client";

import { useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import { Button } from "@/components/ui/button";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";

interface Car {
  id: number;
  brand: string;
  model: string;
  price: number;
  year: number;
}

export default function VehiclesPage() {
  const router = useRouter();
  const [cars, setCars] = useState<Car[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    const user = localStorage.getItem("carRentalUser");
    if (!user) {
      router.push("/");
      return;
    }

    async function loadCars() {
      try {
        const res = await fetch("http://localhost:5152/api/cars");
        if (!res.ok) throw new Error("Error al cargar vehículos");
        const data: Car[] = await res.json();
        setCars(data);
      } catch {
        setError("No se pudieron obtener los vehículos desde la API.");
      } finally {
        setLoading(false);
      }
    }

    loadCars();
  }, [router]);

  function handleLogout() {
    localStorage.removeItem("carRentalUser");
    router.push("/");
  }

  return (
    <main className="min-h-screen bg-zinc-950 p-6 text-zinc-50">
      <div className="mx-auto max-w-4xl space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-2xl font-bold">Vehículos disponibles</h1>
            <p className="text-sm text-zinc-400">
              Datos cargados desde el backend en .NET y MySQL
            </p>
          </div>
          <Button
            variant="outline"
            onClick={handleLogout}
            className="border-zinc-700 bg-zinc-900 text-zinc-50 hover:bg-zinc-800"
          >
            Cerrar sesión
          </Button>
        </div>

        {loading && <p className="text-zinc-400">Cargando vehículos...</p>}
        {error && <p className="text-red-400">{error}</p>}

        {!loading && !error && (
          <div className="rounded-lg border border-zinc-800 bg-zinc-900">
            <Table>
              <TableHeader>
                <TableRow className="border-zinc-800 hover:bg-transparent">
                  <TableHead className="text-zinc-300">ID</TableHead>
                  <TableHead className="text-zinc-300">Marca</TableHead>
                  <TableHead className="text-zinc-300">Modelo</TableHead>
                  <TableHead className="text-zinc-300">Año</TableHead>
                  <TableHead className="text-right text-zinc-300">Precio / día</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {cars.length === 0 ? (
                  <TableRow>
                    <TableCell colSpan={5} className="text-center text-zinc-400">
                      No hay vehículos registrados.
                    </TableCell>
                  </TableRow>
                ) : (
                  cars.map((car) => (
                    <TableRow
                      key={car.id}
                      className="border-zinc-800 hover:bg-zinc-800/50"
                    >
                      <TableCell>{car.id}</TableCell>
                      <TableCell className="font-medium">{car.brand}</TableCell>
                      <TableCell>{car.model}</TableCell>
                      <TableCell>{car.year}</TableCell>
                      <TableCell className="text-right">
                        ${car.price.toFixed(2)}
                      </TableCell>
                    </TableRow>
                  ))
                )}
              </TableBody>
            </Table>
          </div>
        )}
      </div>
    </main>
  );
}