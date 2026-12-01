"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";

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
  const [brand, setBrand] = useState("");
  const [model, setModel] = useState("");
  const [price, setPrice] = useState("");
  const [year, setYear] = useState("2025");
  const [editingId, setEditingId] = useState<number | null>(null);
  const [error, setError] = useState("");

  async function loadCars() {
    const res = await fetch("http://localhost:5152/api/cars");
    if (res.ok) setCars(await res.json());
  }

  useEffect(() => {
    if (!localStorage.getItem("carRentalUser")) {
      router.push("/");
      return;
    }
    loadCars();
  }, [router]);

  async function handleSaveCar(e: React.FormEvent) {
    e.preventDefault();
    setError("");

    const payload = {
      brand,
      model,
      price: parseFloat(price),
      year: parseInt(year, 10),
    };

    const url = editingId
      ? `http://localhost:5152/api/cars/${editingId}`
      : "http://localhost:5152/api/cars";
    const method = editingId ? "PUT" : "POST";

    const res = await fetch(url, {
      method,
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload),
    });

    if (!res.ok) {
      const msg = await res.text();
      setError(msg || "Error al guardar el vehículo.");
      return;
    }

    setBrand("");
    setModel("");
    setPrice("");
    setYear("2025");
    setEditingId(null);
    loadCars();
  }

  function startEdit(car: Car) {
    setEditingId(car.id);
    setBrand(car.brand);
    setModel(car.model);
    setPrice(String(car.price));
    setYear(String(car.year));
  }

  async function handleDelete(id: number) {
    await fetch(`http://localhost:5152/api/cars/${id}`, { method: "DELETE" });
    loadCars();
  }

  function handleLogout() {
    localStorage.removeItem("carRentalUser");
    router.push("/");
  }

  return (
    <main className="min-h-screen bg-zinc-950 p-6 text-zinc-50">
      <div className="mx-auto max-w-5xl space-y-6">
        <div className="flex flex-wrap items-center justify-between gap-4">
          <div>
            <h1 className="text-2xl font-bold">Gestión de Vehículos</h1>
            <p className="text-sm text-zinc-400">Flota registrada en MySQL</p>
          </div>
          <div className="flex gap-2">
            <Link href="/rentals">
              <Button variant="secondary">Ir a Alquileres</Button>
            </Link>
            <Button variant="outline" onClick={handleLogout} className="border-zinc-700 bg-zinc-900">
              Cerrar sesión
            </Button>
          </div>
        </div>

        <Card className="border-zinc-800 bg-zinc-900 text-zinc-50">
          <CardHeader>
            <CardTitle className="text-base">
              {editingId ? `Editando vehículo #${editingId}` : "Registrar nuevo vehículo"}
            </CardTitle>
          </CardHeader>
          <CardContent>
            <form onSubmit={handleSaveCar} className="grid grid-cols-1 gap-3 sm:grid-cols-5">
              <Input
                placeholder="Marca (ej. Audi)"
                value={brand}
                onChange={(e) => setBrand(e.target.value)}
                required
                className="border-zinc-700 bg-zinc-950"
              />
              <Input
                placeholder="Modelo (ej. A4)"
                value={model}
                onChange={(e) => setModel(e.target.value)}
                required
                className="border-zinc-700 bg-zinc-950"
              />
              <Input
                type="number"
                step="0.01"
                placeholder="Precio / día"
                value={price}
                onChange={(e) => setPrice(e.target.value)}
                required
                className="border-zinc-700 bg-zinc-950"
              />
              <Input
                type="number"
                placeholder="Año (2021-2026)"
                value={year}
                onChange={(e) => setYear(e.target.value)}
                required
                className="border-zinc-700 bg-zinc-950"
              />
              <div className="flex gap-2">
                <Button type="submit" className="w-full">
                  {editingId ? "Actualizar" : "Agregar"}
                </Button>
                {editingId && (
                  <Button
                    type="button"
                    variant="ghost"
                    onClick={() => {
                      setEditingId(null);
                      setBrand("");
                      setModel("");
                      setPrice("");
                    }}
                  >
                    Cancelar
                  </Button>
                )}
              </div>
            </form>
            {error && <p className="mt-2 text-sm text-red-400">{error}</p>}
          </CardContent>
        </Card>

        <div className="rounded-lg border border-zinc-800 bg-zinc-900">
          <Table>
            <TableHeader>
              <TableRow className="border-zinc-800">
                <TableHead className="text-zinc-300">ID</TableHead>
                <TableHead className="text-zinc-300">Marca</TableHead>
                <TableHead className="text-zinc-300">Modelo</TableHead>
                <TableHead className="text-zinc-300">Año</TableHead>
                <TableHead className="text-zinc-300">Precio / día</TableHead>
                <TableHead className="text-right text-zinc-300">Acciones</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {cars.map((car) => (
                <TableRow key={car.id} className="border-zinc-800">
                  <TableCell>{car.id}</TableCell>
                  <TableCell className="font-medium">{car.brand}</TableCell>
                  <TableCell>{car.model}</TableCell>
                  <TableCell>{car.year}</TableCell>
                  <TableCell>${car.price.toFixed(2)}</TableCell>
                  <TableCell className="space-x-2 text-right">
                    <Button size="sm" variant="outline" onClick={() => startEdit(car)} className="border-zinc-700">
                      Editar
                    </Button>
                    <Button size="sm" variant="destructive" onClick={() => handleDelete(car.id)}>
                      Eliminar
                    </Button>
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </div>
      </div>
    </main>
  );
}