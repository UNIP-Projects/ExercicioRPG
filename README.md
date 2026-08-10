<div align="center">

# ExercicioRPG

![Status](https://img.shields.io/badge/Status-Concluído-success)
![Curso](https://img.shields.io/badge/Curso-ADS_UNIP-blue)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET_8.0-512BD4?logo=dotnet&logoColor=white)
![Testes](https://img.shields.io/badge/Testes-xUnit-5C2D91)
![Unity](https://img.shields.io/badge/Unity-2022+-000000?logo=unity&logoColor=white)

</div>

---

RPG de terminal desenvolvido em C# (.NET 8), criado como exercício acadêmico durante a graduação em Análise e Desenvolvimento de Sistemas (ADS) na UNIP.

> Jogo de terminal com combate em turnos, habilidades por classe, itens, inventário, quests, mapa textual (Cidade / Floresta / Caverna) e sistema de salvar/carregar em JSON. O projeto inclui testes automatizados com xUnit e um conjunto de scripts-base para uma versão em Unity.

## Sumário

- [Requisitos](#requisitos)
- [Como Rodar](#como-rodar)
- [Testes](#testes)
- [Salvar / Carregar](#salvar--carregar)
- [Exemplo de Gameplay](#exemplo-de-gameplay)
- [Estrutura e Arquitetura](#estrutura-e-arquitetura)
- [Versão Unity (2D)](#versão-unity-2d)
- [Conceitos Aplicados](#conceitos-aplicados)
- [Tecnologias Utilizadas](#tecnologias-utilizadas)
- [Autor](#autor)

## Requisitos

- .NET SDK 8.0+

## Como Rodar

No diretório do projeto:

dotnet build
dotnet run --project Rpg


## Testes

dotnet test


## Salvar / Carregar

- Durante o jogo, use a opção `Salvar`. O arquivo `save.json` será criado no mesmo diretório do jogo.
- Para carregar, escolha `Carregar` no menu inicial. O jogo restaura nome, classe, atributos, itens, área atual e progresso de missão.

## Exemplo de Gameplay

=== RPG de Terminal (.NET 8) ===

Novo Jogo 2) Carregar 3) Sair
Seleção: 1
Informe seu nome: Arthu
Escolha classe: 1) Guerreiro 2) Mago 3) Arqueiro

1
Bem-vindo, Arthu Guerreiro! Vamos começar.

Você está na Cidade.
Há um NPC: 'Ancião da Vila'. Você pode falar com ele.

Ações: 1) Explorar 2) Inventário 3) Status 4) Falar com NPC 5) Mover 6) Salvar 7) Sair ao Menu
Seleção: 4
Você fala com o Ancião da Vila: "Derrote 2 inimigos para proteger a cidade!".

Seleção: 5
Mover para: 1) Cidade 2) Floresta 3) Caverna
Seleção: 2
Você está na Floresta.

Um Lobo apareceu!
[HP: 120/120 | MP: 20/20] vs Lobo (HP 80/80)
Escolha: 1) Atacar 2) Habilidade 3) Item 4) Defender 5) Fugir

2

Golpe Poderoso (Custo 4 MP, CD 0/2)
Arthu usa Golpe Poderoso e causa 17 de dano em Lobo.
Lobo ataca e causa 7 de dano em Arthu.
...
Você derrotou Lobo! Ganhou 25 XP.

## Estrutura e Arquitetura

- `Rpg/Program.cs` — entrada do jogo
- `Rpg/Game.cs` — loop principal e menus
- `Rpg/Core/Stats.cs` — atributos e level up
- `Rpg/Core/Player.cs`, `Rpg/Core/Enemy.cs` — entidades
- `Rpg/Core/Skill.cs` — habilidades com custo/cooldown
- `Rpg/Core/Items/*` — itens e equipamentos
- `Rpg/Core/Inventory.cs` — inventário
- `Rpg/Systems/BattleSystem.cs` — combate em turnos
- `Rpg/Systems/World.cs` — mapa textual e encontros
- `Rpg/Systems/Quest.cs` — missões
- `Rpg/Systems/SaveSystem.cs` — salvar/carregar JSON
- `Rpg.Tests/*` — testes xUnit (dano e level up)

## Versão Unity (2D)

Além do RPG de terminal, o repositório inclui scripts-base e instruções para um RPG 2D em Unity (2022+ / URP) com combate em turnos, na pasta `UnityScripts/`.

**Scripts principais (base):**

- `PlayerController.cs`, `Stats.cs`, `Enemy.cs`
- `Skill.cs`, `Item.cs`, `Inventory.cs`, `Equipment.cs`
- `BattleSystem.cs`, `QuestSystem.cs`, `SaveSystem.cs`
- `GameManager.cs`, `SceneLoader.cs`

Os scripts são desacoplados, usam eventos/Actions para comunicar a UI e funcionam como esqueleto para vincular a GameObjects nas cenas.

**Passos para testar um combate:**

1. Abra o Unity 2022+ e crie um projeto URP.
2. Copie os arquivos de `UnityScripts/` para `Assets/Scripts/`.
3. Crie `Scenes/Overworld` e `Scenes/Battle`.
4. Em `Overworld`, adicione um `GameObject` com `GameManager` e `PlayerController`.
5. Configure um `Canvas` com barras de HP/MP e botões (Atacar / Habilidade / Item / Defender / Fugir).
6. Em `Battle`, adicione `BattleSystem` e os vinculadores da UI.
7. Use ScriptableObjects em `SO/` para cadastrar inimigos e habilidades.
8. No `Build Settings`, adicione ambas as cenas.
9. Clique `Play` → encontro → troca para a cena de batalha → execute ações de turno.

> Observação: os scripts são base e podem exigir ajustes conforme a UI e o fluxo específicos.

## Conceitos Aplicados

- **Programação Orientada a Objetos**: entidades (`Player`, `Enemy`), herança e composição.
- **Arquitetura em camadas**: separação entre `Core` (entidades) e `Systems` (regras de jogo).
- **Padrões de projeto**: sistemas desacoplados comunicando-se por eventos/Actions.
- **Persistência de dados**: serialização e desserialização de estado em JSON.
- **Testes automatizados**: testes unitários com xUnit para dano e level up.
- **Máquina de estados**: controle de turnos e navegação entre áreas.

## Tecnologias Utilizadas

- **C#** — linguagem principal
- **.NET 8.0** — plataforma de execução
- **xUnit** — testes automatizados
- **System.Text.Json** — persistência em JSON
- **Unity 2022+ / URP** — versão 2D (scripts-base)

## Autor

<table>
  <tr>
    <td align="center">
      <a href="https://github.com/TeuzLins">
        <img style="border-radius: 50%;" src="https://github.com/TeuzLins.png" width="100px;" alt="Teuz Lins"/><br />
        <sub><b>Teuz Lins</b></sub>
      </a><br />
      <sub>Back-end / Full Stack Developer</sub>
    </td>
  </tr>
</table>

**Mateus de Lima Lins Prestes**

- GitHub: [@TeuzLins](https://github.com/TeuzLins)
- LinkedIn: [Mateus de Lima Lins Prestes](https://www.linkedin.com/in/mateus-de-lima-lins-prestes-304a812b7/)

Exercício acadêmico do curso de Análise e Desenvolvimento de Sistemas (ADS) — UNIP.
