# SantaDashboard
*Nordpolen Logistikk AS har vokst ut av sine gamle permer og Excel-ark. Julenissen og alvene trenger et moderne kundesystem for å holde oversikt over barn, hendelser gjennom året og gaveønsker. Bak juletemaet ligger et helt vanlig fagsystem med kunderegister, aktivitetslogg og forretningsregler. **We have 16 hours!***

## *Leveransekrav!*
Velg én eller begge utvidelsene, eller bruk tiden på å forbedre brukeropplevelse, søk/filtrering og feilhåndtering.
* Ønskeliste: Alvene kan legge inn gaveønsker på et barn (med prioritet 1–3) og godkjenne eller avslå dem. Regel: Barn med negativ totalscore kan ikke få nye ønsker godkjent. Allerede godkjente ønsker trekkes ikke tilbake selv om poengsummen senere faller.
* Dashboard: En startside som gir nissen nøkkeltall – for eksempel antall barn, fordeling på snillhetsstatus, de siste registrerte hendelsene og oversikt over godkjente gaver.


## Runde 1
Grunnleggende oversikt over barn
* Behov: **Kunne registrere et nytt barn (navn, alder, land)**, se en samlet oversikt over registrerte barn, og åpne en detaljvisning for ett bestemt barn.
* Teknisk:
  * Design et REST API med passende endepunkter og DTO-er.
  * Start gjerne med lagring i minnet for å teste API-kontrakten raskt, og erstatt dette deretter med en relasjonsdatabase og parameteriserte SQL-spørringer i Dapper.
  * Bygg en Vue-frontend med routing mellom oversikt, registrering og detaljvisning.

## Runde 2
* På detaljsiden til et barn skal alvene kunne loggføre hva barnet har gjort gjennom året.
* Behov: Kunne se og registrere hendelser på et barn med beskrivelse, dato og poeng (fra -10 til +10).
  * Forretningsregler:
  * Barnets totale poengsum skal beregnes i backend basert på registrerte hendelser (ikke lagres som et manuelt redigerbart felt).
  * Status avgjøres automatisk av poengsummen: Snill (positiv), Under vurdering (null), eller Slem (negativ).
  * Utvid database, API og frontend til å støtte dette. (Bonus: Skriv enhetstester for poeng- og statusberegningen).

## Runde 3
* Runde 3 – Ønskeliste og/eller Dashboard (Hvis tid)
* Velg én eller begge utvidelsene, eller bruk tiden på å forbedre brukeropplevelse, søk/filtrering og feilhåndtering.
  * Ønskeliste: Alvene kan legge inn gaveønsker på et barn (med prioritet 1–3) og godkjenne eller avslå dem. Regel: Barn med negativ totalscore kan ikke få nye ønsker godkjent. Allerede godkjente ønsker trekkes ikke tilbake selv om poengsummen senere faller.
  * Dashboard: En startside som gir nissen nøkkeltall – for eksempel antall barn, fordeling på snillhetsstatus, de siste registrerte hendelsene og oversikt over godkjente gaver.
