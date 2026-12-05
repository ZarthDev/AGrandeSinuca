# A Grande Sinuca: Operação Taxista

Sinuca arcade 2D em pixel art (Unity). Acostinho Carrara, taxista do subúrbio, disputa o campeonato de
sinuca do bairro para pagar os 100 pastéis do Beiçola no aniversário da sogra, Dona Nenê.

Paródia de fã, sem fins comerciais.

![Menu](docs/menu.png)
![Mesa](docs/mesa.png)

Testado no Unity 6000.6.12f1 (macOS, Apple Silicon).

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
- Fases: Tucão (CPU erra bastante, 30 s), Lineuzinho (22 s), Paulão da Kombi (CPU quase não erra, 16 s).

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
| `Cutscene.cs` | Cutscenes e roteiro |
| `SambaSynth.cs` | Samba-soul procedural (surdo, tamborim, pandeiro, cavaco, baixo, cuíca) |
| `Sfx.cs` | Efeitos sonoros procedurais |
