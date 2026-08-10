# RPG de Terminal em C# (.NET 8)

Jogo RPG de terminal com combate em turnos, habilidades por classe, itens, inventário, quests, mapa textual (Cidade/Floresta/Caverna) e sistema de salvar/carregar em JSON.

## Requisitos

- .NET SDK 8.0+

## Como rodar

No diretório do projeto:

```
dotnet build
dotnet run --project Rpg
```

## Testes

Execute:

```
dotnet test
```

## Salvar/Carregar

- Durante o jogo, use a opção `Salvar`. O arquivo `save.json` será criado no mesmo diretório do jogo.
- Para carregar, escolha `Carregar` no menu inicial. O jogo restaurará nome, classe, atributos, itens, área atual e progresso de missão.

## Exemplo de Gameplay

```
=== RPG de Terminal (.NET 8) ===
1) Novo Jogo  2) Carregar  3) Sair
Seleção: 1
Informe seu nome: Arthu
Escolha classe: 1) Guerreiro  2) Mago  3) Arqueiro
> 1
Bem-vindo, Arthu Guerreiro! Vamos começar.

Você está na Cidade.
Há um NPC: 'Ancião da Vila'. Você pode falar com ele.

Ações: 1) Explorar  2) Inventário  3) Status  4) Falar com NPC  5) Mover  6) Salvar  7) Sair ao Menu
Seleção: 4
Você fala com o Ancião da Vila: "Derrote 2 inimigos para proteger a cidade!".
Continue a lutar para completar a missão.

Seleção: 5
Mover para: 1) Cidade  2) Floresta  3) Caverna
Seleção: 2
Você está na Floresta.
Você ouve criaturas. Encontros são comuns aqui.

Seleção: 1
Um Lobo apareceu!
[HP: 120/120 | MP: 20/20] vs Lobo (HP 80/80)
Escolha: 1) Atacar  2) Habilidade  3) Item  4) Defender  5) Fugir
> 2
1) Golpe Poderoso (Custo 4 MP, CD 0/2)
Escolha habilidade: 1
Arthu usa Golpe Poderoso e causa 17 de dano em Lobo.
Lobo ataca e causa 7 de dano em Arthu.
...
Você derrotou Lobo! Ganhou 25 XP.
Progresso na missão atualizado.
```

## Estrutura e Arquitetura

- `Rpg/Program.cs`: entrada do jogo
- `Rpg/Game.cs`: loop principal e menus
- `Rpg/Core/Stats.cs`: atributos e level up
- `Rpg/Core/Player.cs`, `Rpg/Core/Enemy.cs`: entidades
- `Rpg/Core/Skill.cs`: habilidades com custo/cooldown
- `Rpg/Core/Items/*`: itens e equipamentos
- `Rpg/Core/Inventory.cs`: inventário
- `Rpg/Systems/BattleSystem.cs`: combate em turnos
- `Rpg/Systems/World.cs`: mapa textual e encontros
- `Rpg/Systems/Quest.cs`: missões
- `Rpg/Systems/SaveSystem.cs`: salvar/carregar JSON
- `Rpg.Tests/*`: testes xUnit (dano e level up)

---

# Prompt — RPG 2D em C# (Unity 2022+ / URP)

Além do RPG de terminal, seguem scripts-base e instruções para um RPG 2D em Unity com combate em turnos.

## Pastas sugeridas

- `Scripts/`
- `SO/` (ScriptableObjects)
- `Prefabs/`
- `Scenes/`
- `Art/`
- `UI/`

## Scripts principais (base)

Incluímos um conjunto mínimo de scripts em `UnityScripts/` para acelerar a montagem:
- `PlayerController.cs`, `Stats.cs`, `Enemy.cs`
- `Skill.cs`, `Item.cs`, `Inventory.cs`, `Equipment.cs`
- `BattleSystem.cs`, `QuestSystem.cs`, `SaveSystem.cs`
- `GameManager.cs`, `SceneLoader.cs`

Estes scripts estão desacoplados, usam eventos/Actions para comunicar a UI e funcionam como esqueleto. Você poderá vinculá-los a GameObjects nas cenas.

## Passos para testar um combate

1. Abra o Unity 2022+ e crie um projeto URP.
2. Copie os arquivos de `UnityScripts/` para `Assets/Scripts/`.
3. Crie `Scenes/Overworld` e `Scenes/Battle`.
4. Em `Overworld`, adicione um `GameObject` com `GameManager` e `PlayerController`.
5. Configure um `Canvas` com barras de HP/MP e botões (Atacar/Habilidade/Item/Defender/Fugir).
6. Em `Battle`, adicione `BattleSystem` e vinculadores da UI.
7. Use ScriptableObjects em `SO/` para cadastrar inimigos e habilidades.
8. No `Build Settings`, adicione ambas cenas (`Overworld` e `Battle`).
9. Clique `Play` → encontro → troca para cena de batalha → execute ações de turno.

## Save/Load

- Os scripts usam `JsonUtility` e/ou `System.Text.Json` para persistir estado (PlayerPrefs/arquivo), incluindo inventário e progresso.

Observação: os scripts são base e podem requerer ajustes conforme sua UI/Fluxo específicos.