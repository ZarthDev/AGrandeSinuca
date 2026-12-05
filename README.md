# A Grande Sinuca: Operação Taxista

Sinuca arcade 2D em pixel art (Unity). Acostinho Carrara, taxista do subúrbio, disputa o campeonato de
sinuca do bairro para pagar os 100 pastéis do Beiçola no aniversário da sogra, Dona Nenê.

Paródia de fã, sem fins comerciais.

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

## Regras (estilo arcade)
- Limpe a mesa (bolas 1 a 9) antes de acabarem as **fichas**.
- Perde ficha: tacada sem encaçapar, branca na caçapa, não encostar em nada ou estourar o relógio.
- Pontos: número da bola × 10 × quantidade encaçapada na tacada × sequência (até ×5).
- Bola mais baixa encaçapada: +50. A cada 3 tacadas certas seguidas: +1 ficha. Fichas que sobram: +100 cada.
- Fases: Tucão (6 fichas, 25 s), Lineuzinho (5, 18 s), Paulão da Kombi (4, 12 s).

## Poderes (passe a branca por cima do ícone)
| Poder | Efeito |
|---|---|
| Mira do Taxímetro | Linha de mira longa com tabelas |
| Pastel Turbo | Pontos em dobro na tacada |
| Caçapa Larga | Caçapas 70% maiores na tacada |
| Bola Gorda | Branca gigante na tacada |
| Ficha Extra | +1 ficha na hora |
| Buzinaço | Empurra todas as bolas para a caçapa mais próxima |

## Código
| Arquivo | Papel |
|---|---|
| `Game.cs` | Boot, loop, escala pixel-perfect, fluxo da campanha |
| `PixelCanvas.cs` | Tela 320×180, primitivas, fonte 3×5, paleta |
| `Art.cs` | Retratos, táxi, rua em paralaxe, bar, pastelaria, mesa, ícones |
| `PoolGame.cs` | Física, regras, poderes, HUD |
| `MainMenu.cs` | Menu animado, ajuda, créditos |
| `Cutscene.cs` | Cutscenes e roteiro |
| `SambaSynth.cs` | Samba-soul procedural (surdo, tamborim, pandeiro, cavaco, baixo, cuíca) |
| `Sfx.cs` | Efeitos sonoros procedurais |
