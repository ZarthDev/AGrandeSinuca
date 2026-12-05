# A Grande Sinuca: Operação Taxista

Sinuca arcade 2D em pixel art (Unity). Acostinho Carrara, taxista do subúrbio, disputa o campeonato de
sinuca do bairro para pagar os 100 pastéis do Beiçola no aniversário da sogra, Dona Nenê.

Paródia de fã, sem fins comerciais.

![Capa](docs/capa.png)

![Menu](docs/menu.png)
![Mesa](docs/mesa.png)

Testado no Unity 6000.6.12f1 (macOS, Apple Silicon).

## Bairro e conversas

O bairro vai da casa da família até a igreja. No caminho ficam a pastelaria, o bar, a loja de tacos, a oficina, a banca, a escola e o ponto de ônibus. Do outro lado da rua fica a praça, com chafariz, coreto, picolé e campinho.

Fale com os vizinhos com E e escolha a resposta com 1 a 3, as setas ou o mouse. Algumas respostas dão poderes ou mexem na caixinha:

| Quem | O que dá |
|---|---|
| Bebela | poder |
| Padre Severino | poder |
| Tucão | poder, se você emprestar 20 |
| Pedrinho | R$ 5 |
| Zé do Picolé | cobra 2 |

No táxi, cada corrida paga vai direto para a caixinha. Q encerra o turno sem perder nada.

## Interiores, treino e missões

A casa, a pastelaria, a oficina e o bar têm o interior andável. Os moradores ficam em suas tarefas: a Dona Nenê faz tricô, o Beiçola frita pastel e o Tucão ensaia no palco. Fale com eles com E.

**Modo treino** fica no menu principal. Escolha qualquer adversário para uma partida sem valer dinheiro, com 3 poderes aleatórios.

Segure **TAB** no bairro para ver as missões secundárias:

| Missão | Onde começa | Recompensa |
|---|---|---|
| Ganhar do Mordecai e Rigby na sinuca | fundo do bar | R$ 60 |
| Levar o Seu Madruga até Acapulco (corrida de táxi, no máximo 5 batidas) | ponto de ônibus | R$ 70 |
| Ganhar do Tucão na guitarra | palco do bar | R$ 30 por música e o poder Buzinaço ao vencer as três |

O duelo de guitarra usa as teclas D F J K ou as setas, em 3 músicas originais.

## Copacabana, elenco e roupas

Ao vencer o bairro, o carteiro traz o convite para o **Campeonato Estadual**, disputado em 4 fases no Botequim da Orla (Ana Maria Braga, Renato Gaúcho, Saltitão Colorado e o chefão Marcos Mion), em Copacabana. Na orla estão o calçadão de ondas, a praia, o brechó, o salão de sinuca, o estúdio e o **Maracanã**. O ônibus vai e volta entre o bairro e Copacabana a qualquer momento.

**Elenco jogável:** cada rival vencido vira personagem jogável, com uma habilidade única. Escolha quem joga no modo treino (tecla C) e no estadual.

| Personagem | Habilidade |
|---|---|
| Acostinho | Jeitinho: começa com um poder extra |
| Tucão | Sorte de Cunhado: a primeira falta é perdoada |
| Lineuzinho | Norma Técnica: mira bem mais longa |
| Caco | Classe A: tempo dobrado em cada tacada |
| Raimundo | Geometria: efeito em dobro e mira mais longa |
| Paulão | Força de Kombi: tacadas 30% mais fortes |
| Mordecai e Rigby | Zoeira: a CPU erra 60% mais |
| Kratos | Fúria Espartana: caçapas 30% maiores. Liberado ao vencer Mordecai e Rigby |
| Baianinho | Mão de Ouro: mira, força e efeito de mestre |
| Darth Vader | Lado Sombrio: a CPU erra 40% mais e a mira cresce |
| Doctor Rey | Bisturi: mira enorme e efeito fino |
| Sabotage | Rima no Tempo: mais tempo e mais efeito |
| Superman | Superforça: tacadas 40% mais fortes e caçapas maiores |
| Coringa | Caos: poder extra e a CPU erra mais. Liberado ao terminar o jogo |
| Batman | Cinto de Utilidades: poder extra, mira longa e 1ª falta perdoada. Liberado ao terminar o jogo |

**Roupas:** compre e vista roupas no guarda-roupa da sala ou no brechó da orla.

**Missões de Copacabana** (veja com TAB):

| Missão | Recompensa |
|---|---|
| Duelo de guitarra com o Kurt Cobain Paulista (3 músicas) | R$ 50 por música |
| Levar o Chorão ao estúdio (corrida de táxi) | R$ 80 |
| Vencer o Baianinho de Mauá na sinuca | Taco Lendário |
| Vencer a seleção nos pênaltis no Maracanã | R$ 100 |

**Pênaltis no Maracanã:** cinco cobranças para cada lado, depois alternadas. Cobrando, aperte ESPAÇO três vezes: direção, altura e força (na faixa verde). Defendendo com o Tucão, escolha o canto com A, S ou D antes do chute; o batedor às vezes entrega o canto com o olhar.

Para gerar um save pronto para Copacabana, rode o jogo com `-preparesave`.

## Las Vegas

O campeão estadual recebe um envelope dourado com uma carta de coringa: o **Campeonato Internacional de Sinuca**, em Las Vegas, valendo uma Porsche Macan zero. A van do aeroporto sai do fim da orla de Copacabana. Do aeroporto de Vegas dá para voltar a Copacabana ou ao bairro.

| Fase | Rival | Prêmio |
|---|---|---|
| 1ª fase | Darth Vader | R$ 500 e o Sabre de Luz Vermelho (taco) |
| Semi | Doctor Rey | R$ 700 |
| Final | Coringa | ? |

Na final, quando só falta a bola 8 para alguém, o Batman invade a arena. O Coringa era o dono da J. Corp e lavava, na sinuca, o dinheiro do superfaturamento dos pastéis do bairro. A Porsche vai para leilão, o Acostinho ganha o **Batmóvel** e o Batman o leva para a **Batcaverna**, onde os dois jogam uma partida antes dos créditos finais.

No Strip ficam a loja Tacos do Strip, o cassino Palácio Neon (caça-níquel com a caixinha), a Mega Arena, o palco de rap, o Salão Estrela, a garagem e o aeroporto.

**Missões de Las Vegas:**

| Missão | Recompensa |
|---|---|
| Batalha de rap contra o Sabotage (escolha a rima e mande na batida) | R$ 150 e libera o Sabotage |
| Levar o Flash de táxi até a Torre da Justiça | R$ 120 |
| Vencer o Superman na sinuca | R$ 200 e libera o Superman |

**Depois do final:** o mundo continua aberto. A Mega Arena vira o Torneio dos Campeões, com revanches mais difíceis contra Vader, Doctor Rey e Coringa valendo caixinha, além de revanche com o Batman. Na garagem você troca entre o táxi e o Batmóvel. Vader, Doctor Rey, Sabotage, Superman, Coringa e Batman entram no elenco jogável.

**Mesas por mundo:** no bairro, madeira e feltro verde. Em Copacabana, borda preta e feltro azul. Em Vegas e na Batcaverna, neon, filete dourado e feltro roxo. No Arkham, aço com rebites e feltro vermelho; no esgoto, ferrugem e feltro verde-lodo.

Para gerar um save pronto para Las Vegas, rode o jogo com `-preparevegas`.

## Asilo Arkham: o pós-jogo

Depois do final, o Batman (no Strip) ou o aeroporto de Vegas levam de Batwing ao **Asilo Arkham**, um mapa grande sob chuva. O Hugo Strange tomou o asilo e montou o **Torneio da Prisão**: cada detento que perde volta para a cela.

| Fase | Rival | Prêmio |
|---|---|---|
| 1ª rodada | Pinguim | R$ 400 |
| 2ª rodada | Ra's al Ghul | R$ 450 |
| Quartas | Harley Quinn | R$ 500 |
| Semi | Duas-Caras | R$ 600 |
| Final | Hugo Strange | R$ 1000 |

**Missões do Arkham:**

| Missão | Como | Recompensa |
|---|---|---|
| Salvar o Jason Todd | Furtividade na Segurança Máxima: pegue a chave, abra a cela e fuja sem entrar na luz das lanternas | R$ 250 e libera o Jason |
| Sinuca nos esgotos do Crocodilo | Partida na mesa do esgoto (bueiro no pátio) | R$ 250 e libera o Croc |
| Tango com a Mulher-Gato | Ritmo de setas na ala psiquiátrica (70% de acertos) | R$ 200 e libera a Mulher-Gato |

Pelo mapa: ala psiquiátrica, salão do torneio, segurança máxima com o Coringa na cela de vidro, estufa botânica, laboratório criogênico, diretoria do Strange, arquivo (biografias), mansão e estátua do fundador, mesa de chá abandonada, tanque de veneno, milharal com espantalho e **10 troféus da Charada** escondidos. Para um save pronto, rode com `-preparearkham`.

## Sistemas

- **Músicas por mundo e por modo** (`SambaSynth.Play(Song)`): samba de roda no bairro, bossa nova em Copacabana, lounge funk em Vegas, órgão e caixinha de música no Arkham; sinuca com faixa própria por mundo (inclusive o esgoto), rock de chip na corrida, batucada nos pênaltis, boom bap no rap, tango com bandoneon, trilha de furtividade, cassino, cutscene e créditos.
- **Falas únicas** (`Lines.cs`): cada personagem tem voz própria para encaçapar, provocar, errar, falta, bola 8 e saída. Vale para o rival e para quem o jogador controla.
- **Mundo aberto:** `F` entra e sai do carro (táxi ou Batmóvel, 2,6× mais rápido); `C` troca para outro personagem liberado.
- **Opções** (menu e pausa): volume da música, dos efeitos, sensibilidade da mira, velocidade do texto e tela cheia.
- **New Game+:** liberado depois do final. A CPU erra 40% menos e o relógio tem 3 s a menos. Elenco, tacos, roupas e conquistas ficam.
- **Conquistas:** 18 conquistas. Liberar todas dá a roupa lendária **Rick Sanchez** do Acostinho no guarda-roupa.
- **Biografias:** fichas de arquivo de cada personagem, com perfil e como ele entrou na história (no menu e no arquivo do Arkham).
- **Elenco:** 23 jogáveis.

## Build e autoteste
```bash
Unity -batchmode -quit -projectPath . -executeMethod BuildScript.BuildMac
Builds/AGrandeSinuca.app/Contents/MacOS/* -autotest -shots /tmp/shots
```
O autoteste percorre menu, cutscenes e uma tacada, salva capturas e fecha o jogo.

## Como rodar
1. Instale o **Unity 6 LTS** (6000.0.x) pelo Unity Hub.
2. Unity Hub → *Add project from disk* → selecione esta pasta.
3. Dê **Play** em qualquer cena (até a "Untitled"): o jogo se monta sozinho por código
   (`Game.Boot`, `RuntimeInitializeOnLoadMethod`).
4. Para gerar build: salve a cena aberta (ex.: `Assets/Main.unity`) e adicione-a em *Build Profiles*.

Nada de assets externos: sprites, cenários, fonte bitmap, trilha de samba e efeitos são gerados em código.

## Controles
| Ação | Tecla |
|---|---|
| Mirar | Mouse (A/D ou setas = ajuste fino, Shift = mais fino) |
| Força | Segure clique/Espaço, solte para tacar (barra vai e volta) |
| Efeito na branca | W/S (seguida / puxada) |
| Cancelar tacada | Botão direito |
| Usar poder | 1, 2, 3 ou clique no painel |
| Pular cutscene / sair da partida | Esc |

## Regras (bola 8 contra a CPU)
- Um jogador por vez; você dá a saída. A mesa começa aberta.
- A primeira bola encaçapada sem falta define os grupos: lisas (1-7) ou listradas (9-15).
- Encaçapou bola do seu grupo: continua jogando. Errou: passa a vez.
- Falta (branca na caçapa, não acertar nada, tocar primeiro na bola errada, tempo esgotado): o adversário joga com bola na mão.
- Vence quem limpar o próprio grupo e depois encaçapar a 8. A 8 antes da hora ou com falta: perde.
- Fases: Tucão, Lineuzinho, Caco Antibes, Professor Raimundo e Paulão da Kombi (cada uma com CPU mais certeira e menos tempo).
- Os personagens comentam cada tacada. Na tacada da bola 8, câmera lenta com zoom.

## Bairro, táxi e tacos
- Entre as partidas você anda pelo bairro: casa, pastelaria, bar (próxima partida), loja de tacos e oficina. Alguns personagens dão poderes.
- O táxi estacionado abre um turno de corridas: W/S troca de faixa, A/D freia e acelera; passe devagar na faixa de cima perto de quem acena. O que ganhar vai para a caixinha.
- Com a caixinha você compra tacos em duas lojas (bairro e orla), com barras de MIRA, FORÇA, EFEITO e CONTROLE. Alguns tacos só saem como prêmio (Lendário do Baianinho, Campeão Estadual).
- Esc pausa; o progresso é salvo ao chegar no bairro.

## Retratos por foto
Coloque fotos em `Assets/StreamingAssets/Retratos/<id>.png` (acostinho, bebela, nene, beicola, tucao, lineuzinho, caco, raimundo, paulao). O jogo pixeliza e anima a boca; a altura da boca de cada foto fica em `boca.txt`. As fotos ficam fora do git.

## Poderes (passe a branca por cima do ícone)
| Poder | Efeito |
|---|---|
| Mira do Taxímetro | Linha de mira longa com tabelas |
| Pastel Turbo | Encaçapou do seu grupo: some mais uma bola sua |
| Caçapa Larga | Caçapas 70% maiores na tacada |
| Bola Gorda | Branca gigante na tacada |
| Bandeira 2 | Errou sem falta: joga de novo |
| Buzinaço | Empurra as suas bolas para a caçapa mais próxima (vale como tacada) |

## Código
| Arquivo | Papel |
|---|---|
| `Game.cs` | Boot, loop, escala pixel-perfect, fluxo da campanha |
| `PixelCanvas.cs` | Tela 320×180, primitivas, fonte 3×5, paleta |
| `Art.cs` | Retratos, táxi, rua em paralaxe, bar, pastelaria, mesa, ícones |
| `PoolGame.cs` | Física, regras da bola 8, CPU, poderes, HUD |
| `MainMenu.cs` | Menu animado, ajuda, créditos |
| `LasVegas.cs` | Mundo de Las Vegas, missões e Torneio dos Campeões |
| `VegasArt.cs` | Cenários de Vegas, arena, Batcaverna e Torre da Justiça |
| `Casino.cs` | Caça-níquel do Palácio Neon |
| `RapBattle.cs` | Batalha de rap contra o Sabotage |
| `Football.cs` | Disputa de pênaltis no Maracanã |
| `EndCredits.cs` | Créditos finais na Batcaverna |
| `Cutscene.cs` | Cutscenes e roteiro |
| `SambaSynth.cs` | Sintetizador procedural com uma faixa por mundo e por modo |
| `Arkham.cs` | Mundo do Asilo Arkham, missões e troféus |
| `ArkhamArt.cs` | Cenários do Arkham, esgoto, ala psiquiátrica e salão do torneio |
| `Stealth.cs` | Missão de furtividade do Jason Todd |
| `Tango.cs` | Tango de setas com a Mulher-Gato |
| `Lines.cs` | Falas de cada personagem durante a sinuca |
| `Rider.cs` | Carro e troca de personagem no mundo aberto |
| `Systems.cs` | Opções, conquistas e tela de conquistas |
| `Bios.cs` | Arquivo de biografias |
| `Cover.cs` | Capa do jogo |
| `Sfx.cs` | Efeitos sonoros procedurais |
