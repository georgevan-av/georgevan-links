# 🌍 Infinite Worlds — MVP

Jogo 3D casual de aventura, exploração e fases em um arquipélago de ilhas flutuantes.
Visual colorido e amigável, para crianças e adultos. **Android, iOS e Windows PC.**

> **Regra de ouro da economia:** dinheiro nunca compra poder. Skins e pets são
> cosméticos/auxiliares leves — zero pay-to-win.

---

## 1. Estrutura do projeto

```
InfiniteWorlds/
├── Packages/manifest.json          # Dependências (uGUI + módulos padrão)
├── ProjectSettings/                # Versão do Unity + tags (MovingPlatform)
└── Assets/
    ├── Scenes/                     # 13 cenas (geradas pelo assistente — ver seção 3)
    ├── Prefabs/  Materials/  UI/  Audio/  ScriptableObjects/   # reservadas p/ assets
    └── Scripts/
        ├── Core/          # GameManager, GameBootstrap, SceneLoader, Pool, Sfx, HubDirector, eventos, paleta
        ├── Player/        # Controle (PC+mobile), câmera orbital, joystick virtual, aparência, fábrica
        ├── Combat/        # Vida, combate do jogador, inimigos, projéteis, chefes (3)
        ├── UI/            # Menu, HUD, loja, missões, passe, recompensas, configurações, seleção de mundos, personalização
        ├── Inventory/     # Itens colecionáveis por id (troféus de chefe, itens de evento)
        ├── Pets/          # 6 pets com nível, raridade, habilidade e evolução visual
        ├── Skins/         # 8 skins com raridades (só cosméticas)
        ├── Multiplayer/   # INetworkService (arquitetura pronta p/ Photon/NGO), lobby, emotes, nametag
        ├── Levels/        # Banco de 18 fases, construtor procedural, moedas, baús, portal, plataformas
        ├── MapEditor/     # Editor de mapas com blocos + save JSON
        ├── Island/        # Ilha pessoal com construção
        ├── Economy/       # Moedas, cristais, energia, recompensa diária
        ├── Progression/   # XP/nível, missões diárias, conquistas, passe de temporada
        ├── SaveSystem/    # Save local completo em JSON
        └── Editor/        # Assistente de configuração (menu "Infinite Worlds")
```

**Cenas (13):** Boot, MainMenu, HubWorld, CharacterCustomization, WorldSelect,
Level_Forest_01, Level_Desert_01, Level_Ice_01, Boss_Forest, Boss_Desert, Boss_Ice,
PlayerIsland, MapEditor.

As cenas ficam **vazias no disco** (leves): todo o conteúdo é montado em runtime pelo
`GameBootstrap` conforme o nome da cena. As 5 fases de cada bioma reutilizam a mesma
cena com **geração procedural por semente** (mesma semente = mesma fase sempre).

## 2. Scripts principais

| Sistema | Arquivo | O que faz |
|---|---|---|
| Bootstrap | `Core/GameBootstrap.cs` | Monta cada cena automaticamente; funciona até dando Play em cena vazia |
| Jogo | `Core/GameManager.cs` | Singleton persistente, auto-save, energia |
| Save | `SaveSystem/SaveSystem.cs` | JSON em `persistentDataPath` com nome, nível, XP, moedas, cristais, skins, pets, fases, ilha |
| Jogador | `Player/PlayerController.cs` | WASD/joystick, pulo duplo, corrida, plataformas móveis, coyote time |
| Câmera | `Player/PlayerCamera.cs` | Orbital: mouse (PC) / arrastar (mobile), anti-clipping |
| Entrada | `Player/InputManager.cs` | Camada única PC+mobile (joystick + 5 botões virtuais) |
| Visual | `Player/PlayerAppearance.cs` | Personagem por primitivas: cabelo, rosto, olhos, roupa, acessórios, chapéu da skin |
| Fases | `Levels/LevelBuilder.cs` | Ilhas flutuantes procedurais, moedas, inimigos, baú secreto, plataforma móvel, portal |
| Objetivos | `Levels/LevelManager.cs` | Estrelas (1–3), recompensas, respawn, resultados |
| Chefes | `Combat/Bosses.cs` | Guardião Raiz, Escorpião Colossal, Rei Cristalino — 3 padrões + fase de fúria |
| Economia | `Economy/CurrencyManager.cs` | Moedas (jogando), cristais (eventos/conquistas), energia (5, +1/10min) |
| Missões | `Progression/MissionSystem.cs` | 4 diárias com reset por data |
| Passe | `Progression/SeasonPassSystem.cs` | 20 níveis, recompensa final: skin Astronauta |
| Loja | `UI/ShopUI.cs` | Skins e pets — só cosméticos |
| Multiplayer | `Multiplayer/INetworkService.cs` | Interface pronta p/ Photon Fusion ou Netcode (instruções no arquivo) |
| Editor de mapas | `MapEditor/MapEditorManager.cs` | Blocos, salvar/carregar JSON, modo teste jogável |
| Ilha | `Island/IslandManager.cs` | Casa, árvores, decoração, baús — persistidos no save |

## 3. Como rodar no Unity

1. Instale o **Unity 2022.3 LTS** (Unity Hub → Installs → 2022.3.x) com os módulos
   *Android Build Support* e *Windows Build Support*.
2. Unity Hub → **Open** → selecione a pasta `InfiniteWorlds/`.
3. Aguarde a importação e a compilação dos scripts.
4. Na barra superior: **Infinite Worlds → 1. Configurar Projeto (Cenas + Build Settings)**.
   Isso cria as 13 cenas, registra tudo no Build Settings e aplica as configurações.
5. Aperte **Play** na cena `Boot`. Fluxo: logo → criação de personagem → menu → hub → fases.

Controles PC: **WASD** move • **Espaço** pula (2x = pulo duplo) • **Shift** corre •
**botão direito do mouse** gira a câmera • **clique esquerdo** ataca • **E** interage • **Q** habilidade.
Para testar os controles mobile no PC: Configurações → "Controles de toque no PC".

## 4. Build para Android

1. **File → Build Settings → Android → Switch Platform**.
2. Confirme que as 13 cenas estão na lista (o assistente já fez isso).
3. **Player Settings** (já pré-configurado pelo assistente):
   - Package name: `com.georgevan.infiniteworlds`
   - Minimum API Level: 23 (Android 6.0)
   - Orientação: paisagem
   - Recomendado: Scripting Backend **IL2CPP** + Target Architectures **ARM64** (exigência da Play Store)
4. **Build** → gera o `.apk` (testes) ou **Build App Bundle (.aab)** para a Play Store.
5. Para assinar: Player Settings → Publishing Settings → crie um **Keystore** (guarde a senha!).

## 5. Build para PC (Windows)

1. **File → Build Settings → Windows, Mac, Linux → Switch Platform**.
2. Target Platform: Windows, Architecture: x86_64.
3. **Build** → escolha uma pasta → gera `InfiniteWorlds.exe`.

*(iOS: mesma base — Build Settings → iOS gera projeto Xcode; requer Mac + conta Apple Developer.)*

## 6. O que já está pronto ✅

- [x] Fluxo completo: Boot → criar personagem → menu → hub → escolher fase → jogar → ganhar moedas/XP → desbloquear/equipar skin e pet → voltar ao hub → visitar ilha → salvar
- [x] Hub principal 3D com portais interativos e emotes
- [x] 3 biomas (Floresta, Deserto, Gelo) × 5 fases procedurais + 1 chefe cada (18 fases)
- [x] Chefes com barra de vida, 3 padrões de ataque, fase de fúria e recompensa especial
- [x] Objetivos por fase (portal, moedas, baú secreto, inimigos) + ranking de 1–3 estrelas
- [x] Personalização: estilo, cabelo (4), cor de cabelo (6), rosto (3), olhos (3), tom de pele (4), roupa (6), acessórios (4)
- [x] 8 skins com raridades (Aventureiro, Pirata, Ninja, Mago, Astronauta, Cavaleiro, Robô, Explorador do Gelo) — 100% cosméticas
- [x] 6 pets (Raposa, Dragão Bebê, Coruja, Gato, Cachorro, Pinguim) com nível, habilidade auxiliar equilibrada e evolução visual (nv. 5 e 10)
- [x] Economia: moedas (jogando), cristais (conquistas/missões/chefes/passe), energia com regeneração
- [x] Missões diárias, conquistas, recompensa diária (ciclo 7 dias), passe de temporada (20 níveis)
- [x] Loja sem pay-to-win
- [x] Ilha pessoal com construção (casa, árvores, flores, baús, cercas, fonte)
- [x] Editor de mapas com blocos + save/load JSON + modo teste jogável
- [x] Controles PC e mobile (joystick virtual + botões)
- [x] Save local completo em JSON com auto-save
- [x] Arquitetura multiplayer pronta (INetworkService + lobby Solo/Duo/Squad)
- [x] Pooling (moedas, inimigos, projéteis), fog + cores por bioma, 60 fps target
- [x] Todo o texto em português brasileiro

## 7. O que falta para lançar oficialmente 🚧

**Conteúdo e visual**
- Substituir primitivas por modelos 3D reais (personagens, pets, cenário) + animações (Animator)
- Música e efeitos sonoros profissionais (hoje são tons gerados em código)
- Partículas e juice (coleta, dano, vitória)
- Mais fases, biomas e eventos sazonais

**Multiplayer online**
- Implementar `NetcodeNetworkService` (ou Photon Fusion) atrás da `INetworkService`
- Unity Relay/Lobby ou Photon Rooms para salas Duo/Squad
- Sincronizar posição, skin, pet e emotes (instruções detalhadas em `Multiplayer/INetworkService.cs`)
- Backend para salvar progresso na nuvem e compartilhar mapas de jogadores

**Produto**
- Tutorial/onboarding para novos jogadores
- Localização adicional (inglês, espanhol)
- Analytics (Unity Analytics/Firebase), crash reporting
- Compras opcionais de cristais (IAP) — mantendo a regra "dinheiro não compra poder"
- LGPD/COPPA: política de privacidade e consentimento (público inclui crianças)
- Testes em aparelhos intermediários reais + ajuste fino de qualidade

## 8. Próximos passos para publicar

**Google Play (Android)**
1. Conta Google Play Console (taxa única de US$ 25).
2. Build **.aab** assinado com keystore próprio (IL2CPP + ARM64).
3. Preencher ficha da loja: nome, descrição, ícone 512px, capturas, banner.
4. Classificação etária (questionário IARC) e declaração de segurança de dados.
5. Teste interno → teste fechado (obrigatório para contas novas) → produção.

**App Store (iOS)**
1. Conta Apple Developer (US$ 99/ano) + um Mac com Xcode.
2. Build Settings → iOS → gerar projeto Xcode → assinar com certificado de distribuição.
3. Subir pelo Xcode/Transporter → TestFlight para testes → revisão da Apple.
4. Ficha da loja + política de privacidade obrigatória (link público).

**Recomendações finais**
- Rodar beta fechado com 20–50 jogadores antes do lançamento.
- Configurar CI (Unity Cloud Build ou GitHub Actions + game-ci) para builds automáticas.
- Planejar a Temporada 2 do passe antes do lançamento para reter jogadores.
