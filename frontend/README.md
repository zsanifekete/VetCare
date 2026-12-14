# VetCare frontend

Magyar nyelvű, reszponzív React felület a VetCare ASP.NET Core API-hoz.

## Követelmények

- Node.js 20 vagy újabb
- Az ASP.NET Core API a `http://localhost:5197` címen fut (`http` launch profile)

## Indítás fejlesztői módban

```bash
cd frontend
npm install
npm run dev
```

Nyisd meg a Vite által kiírt címet (alapértelmezésben `http://localhost:5173`). A fejlesztői szerver az `/api` kéréseket továbbítja az API-nak. Ha az API más címen fut, állítsd át a `vite.config.ts` proxy `target` értékét.

## API-cím beállítása

A fejlesztői proxy alapértelmezés szerint a `http://localhost:5197` API-címre továbbít. Ha más címen fut az API, a `VITE_API_PROXY_TARGET` változóval állítsd át. Telepítéskor a `VITE_API_URL` változóval adható meg az API teljes címe, például:

```env
VITE_API_URL=https://api.example.com/api
```

## Felületek

- Bejelentkezés és kisállat-tulajdonosi regisztráció
- Szerepkör alapján szűrt navigáció és védett útvonalak
- Dashboard, kisállat- és gazdinyilvántartás, kisállat adatlap/idővonal
- Időpontok, vizsgálatok, oltások és saját profil
- Keresés, űrlapvalidáció, betöltési állapot és API-hibaüzenetek

## Megjegyzések

- A kliens az API DTO-inak enum értékeit numerikusan küldi és olvassa, az ASP.NET alapértelmezett JSON beállításaihoz igazítva.
- A JWT helyben, `localStorage`-ban tárolódik; kijelentkezéskor és lejárt/érvénytelen tokenre törlődik.
- A regisztráció csak a backend által engedélyezett `PetOwner` szerepkört hozza létre.
- A `GET /api/Users/veterinarians` végpont az aktív állatorvosokat adja vissza az időpontfoglaláshoz.
