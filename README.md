# API Gateway (general, config-driven)

Gateway ASP.NET Core MVC untuk memanggil API vendor/client mana pun. Vendor, operation, auth, bentuk request
dan response didefinisikan di `clients/{nama}.json` -- menambah vendor/operation = edit config, bukan kode.

## Jalankan
    cp .env.example .env        # isi API key gateway + kredensial vendor
    docker compose up --build   # atau: dotnet run

## Panggil
    POST /gateway/{client}/{entity}/{operation}      (header X-Api-Key)
    Header X-Gateway-DryRun: true  -> hanya render request, TIDAK memanggil vendor
    GET  /gateway/clients          -> daftar client/entity/operation

Contoh ada di `examples/requests.http`. Panduan lengkap menambah vendor/operation: lihat dokumen
"Panduan Menambah Vendor dan API" (dikirim terpisah).
