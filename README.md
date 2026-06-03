# 🎨 MEMORY

## Descrizione del Gioco

**Color Sequence Game** è un videogioco di memoria e concentrazione ispirato ai classici giochi di tipo *Simon Says*. Il giocatore deve osservare una sequenza di colori mostrata dal sistema e riprodurla correttamente utilizzando una griglia composta da nove pulsanti colorati.

L'obiettivo principale è memorizzare sequenze sempre più lunghe, mantenendo alta l'attenzione e rispettando i limiti di tempo imposti dal gioco.

---

# Avvio del Gioco

All'apertura dell'applicazione viene mostrata una prima pagina contenente:

- Un pulsante **Regole**
- Un pulsante **Start**

Premendo il pulsante **Regole**, il giocatore può consultare le istruzioni del gioco.

Premendo il pulsante **Start**, il giocatore accede alla seconda pagina.

Nella seconda pagina il giocatore può selezionare uno dei livelli di difficoltà disponibili:

- 🟢 Easy
- 🟡 Medium
- 🟠 Hard
- 🔴 Ludicrous

Dopo aver scelto la difficoltà, il giocatore passa alla terza pagina.

Nella terza pagina vengono mostrate nuovamente le regole del gioco e, una volta terminata la lettura, la partita ha inizio.

---

# Struttura del Gioco

Il campo di gioco è costituito da una griglia fissa **3×3**, composta da **9 pulsanti colorati**, ognuno associato a un colore differente.

Il sistema genera una sequenza di colori che il giocatore deve osservare e memorizzare.

La sequenza cresce progressivamente:

- Primo round: vengono mostrati 2 colori.
- Se il giocatore indovina:
  - la sequenza riparte dai primi 2 colori.
  - viene aggiunto un terzo colore casuale.
- Se il giocatore indovina nuovamente:
  - vengono riproposti i 3 colori precedenti.
  - viene aggiunto un quarto colore casuale.

Questo processo continua fino a raggiungere una sequenza composta da **10 colori**.

> **Nota:** i colori possono comparire più volte nella stessa sequenza.

---

# Livelli di Difficoltà

Sono disponibili quattro livelli di difficoltà:

- 🟢 Easy
- 🟡 Medium
- 🟠 Hard
- 🔴 Ludicrous

La dimensione della griglia rimane sempre invariata.

La difficoltà influisce esclusivamente sulla velocità di visualizzazione della sequenza.

---

# Tempi di Visualizzazione

| Difficoltà | Tempo di Illuminazione |
|------------|------------------------|
| Easy | 4 secondi |
| Medium | 3 secondi |
| Hard | 2 secondi |
| Ludicrous | 1 secondo |

Il tempo rappresenta la durata della visualizzazione della sequenza che il giocatore deve memorizzare.

---

# Tempo di Ragionamento

Al termine della visualizzazione della sequenza, il giocatore dispone di **8 secondi fissi** per:

- ricordare la sequenza appena mostrata;
- cliccare i pulsanti nell'ordine corretto.

Se il tempo scade prima del completamento della sequenza:

- la partita termina immediatamente;
- il giocatore perde automaticamente.

---

# Obiettivo del Gioco

La sequenza:

- è ordinata;
- viene generata automaticamente dal sistema;
- aumenta progressivamente di lunghezza.

Per vincere, il giocatore deve:

- riprodurre correttamente tutte le sequenze;
- non commettere errori;
- rispettare il tempo di ragionamento disponibile;
- completare una sequenza finale composta da 10 colori.

---

# Condizioni di Sconfitta

Il giocatore perde la partita se:

1. Seleziona un colore errato nella sequenza.
2. Supera gli 8 secondi disponibili per rispondere.

In entrambi i casi:

- la partita termina;
- viene visualizzato un messaggio esplicativo.

---

# Messaggi di Sconfitta

## ❌ Errore nella Sequenza

```text
Hai perso!
La sequenza corretta era:
[elenco corretto dei colori]
```

## ⏱️ Tempo Scaduto

```text
Hai perso!
Ci hai messo troppo tempo a ragionare
e gli 8 secondi a disposizione sono scaduti.
```

---

# Condizione di Vittoria

Il giocatore ottiene la vittoria quando riesce a completare correttamente una sequenza composta da **10 colori consecutivi**.

La vittoria viene registrata e salvata nei risultati del giocatore.

---

# Chiusura del Gioco

È presente un pulsante **Stop**.

Quando il giocatore lo preme:

1. La partita viene interrotta.
2. Il programma termina l'esecuzione.
3. L'applicazione viene chiusa definitivamente.

---

# Identità del Gioco

Color Sequence Game combina elementi appartenenti a diversi generi:

- Memory Game
- Color Game
- Simon Says

Le abilità richieste al giocatore sono:

- concentrazione;
- memoria visiva;
- rapidità decisionale;
- gestione del tempo.

La difficoltà del gioco non dipende dalla quantità di elementi presenti sullo schermo, ma dalla velocità con cui la sequenza viene mostrata al giocatore.
