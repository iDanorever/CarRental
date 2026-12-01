"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";

interface Car {
  id: number;
  brand: string;
  model: string;
  price: number;
}

interface Rental {
  id: number;
  carName: string;
  userEmail: string;
  startDate: string;
  endDate: string;
  price: number;
}

export default function RentalsPage() {
  const router = useRouter();
  const [cars, setCars] = useState<Car[]>([]);
  const [rentals, setRentals] = useState<Rental[]>([]);
  const [carId, setCarId] = useState("");
  const [startDate, setStartDate] = useState("");
  const [endDate, setEndDate] = useState("");
  const [error, setError] = useState("");

  async function loadData() {
    const [carsRes, rentalsRes] = await Promise.all([
      fetch("http://localhost:5152/api/cars"),
      fetch("http://localhost:5152/api/rentals"),
    ]);
    if (carsRes.ok) {
      const carsData = await carsRes.json();
      setCars(carsData);
      if (carsData.length > 0 && !carId) setCarId(String(carsData[0].id));
    }
    if (rentalsRes.ok) setRentals(await rentalsRes.json());
  }

  useEffect(() => {
    if (!localStorage.getItem("carRentalUser")) {
      router.push("/");
      return;
    }
    loadData();
  }, [router]);

  async function handleCreateRental(e: React.FormEvent) {
    e.preventDefault();
    setError("");

    const stored = JSON.parse(localStorage.getItem("carRentalUser") || "{}");
    const res = await fetch("http://localhost:5152/api/rentals", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        userId: stored.userId || 1,
        carId: parseInt(carId, 10),
        startDate,
        endDate,
      }),
    });

    if (!res.ok) {
      const data = await res.json().catch(() => ({}));
      setError(data.message || "Error al registrar el alquiler.");
      return;
    }

    setStartDate("");
    setEndDate("");
    loadData();
  }

  return (
    <main className="min-h-screen bg-zinc-950 p-6 text-zinc-50">
      <div className="mx-auto max-w-5xl space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-2xl font-bold">Alquiler de Vehículos</h1>
            <p className="text-sm text-zinc-400">Reserva de flota y cálculo automático por días</p>
          </div>
          <Link href="/vehicles">
            <Button variant="outline" className="border-zinc-700 bg-zinc-900">
              Volver a Vehículos
            </Button>
          </Link>
        </div>

        <Card className="border-zinc-800 bg-zinc-900 text-zinc-50">
          <CardHeader>
            <CardTitle className="text-base">Nuevo alquiler</CardTitle>
          </CardHeader>
          <CardContent>
            <form onSubmit={handleCreateRental} className="grid grid-cols-1 gap-4 sm:grid-cols-4">
              <div className="space-y-1">
                <Label>Vehículo</Label>
                <select
                  value={carId}
                  onChange={(e) => setCarId(e.target.value)}
                  className="h-9 w-full rounded-md border border-zinc-700 bg-zinc-950 px-3 text-sm"
                >
                  {cars.map((c) => (
                    <option key={c.id} value={c.id}>
                      {c.brand} {c.model} (${c.price}/día)
                    </option>
                  ))}
                </select>
              </div>
              <div className="space-y-1">
                <Label>Fecha inicio</Label>
                <Input
                  type="date"
                  value={startDate}
                  onChange={(e) => setStartDate(e.target.value)}
                  required
                  className="border-zinc-700 bg-zinc-950"
                />
              </div>
              <div className="space-y-1">
                <Label>Fecha devolución</Label>
                <Input
                  type="date"
                  value={endDate}
                  onChange={(e) => setEndDate(e.target.value)}
                  required
                  className="border-zinc-700 bg-zinc-950"
                />
              </div>
              <div className="flex items-end">
                <Button type="submit" className="w-full">
                  Registrar alquiler
                </Button>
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
                <TableHead className="text-zinc-300">Vehículo</TableHead>
                <TableHead className="text-zinc-300">Cliente</TableHead>
                <TableHead className="text-zinc-300">Desde</TableHead>
                <TableHead className="text-zinc-300">Hasta</TableHead>
                <TableHead className="text-right text-zinc-300">Total</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {rentals.length === 0 ? (
                <TableRow>
                  <TableCell colSpan={6} className="text-center text-zinc-400">
                    Aún no hay alquileres registrados.
                  </TableCell>
                </TableRow>
              ) : (
                rentals.map((r) => (
                  <TableRow key={r.id} className="border-zinc-800">
                    <TableCell>{r.id}</TableCell>
                    <TableCell className="font-medium">{r.carName}</TableCell>
                    <TableCell>{r.userEmail}</TableCell>
                    <TableCell>{new Date(r.startDate).toLocaleDateString()}</TableCell>
                    <TableCell>{new Date(r.endDate).toLocaleDateString()}</TableCell>
                    <TableCell className="text-right font-semibold">${r.price.toFixed(2)}</TableCell>
                  </TableRow>
                ))
              )}
            </TableBody>
          </Table>
        </div>
      </div>
    </main>
  );
}