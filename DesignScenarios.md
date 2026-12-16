# Cenários de combate

Nas rotas a partir da terceira fase regional, a terceira onda recebe um reforço adicional. A partir da quarta fase, a segunda onda também recebe reforço. A formação reserva uma posição própria para o terceiro inimigo e mantém o chefe no segundo lugar. Checkpoints antigos com dois inimigos continuam carregáveis.

O Nácar usa geometria 3D para o ambiente de combate. A câmera enquadra uma parte da cena em perspectiva de três quartos. O céu pode usar uma textura panorâmica distante. As telas de apresentação podem usar ilustrações próprias.

Nos Terraços da Vigília, os encontros ficam nos pontos Z = 0, 7,2 e 14,4 do Unity. Balizas entre os encontros e portais laterais ajudam a perceber o deslocamento. A equipe e a câmera percorrem a mesma geometria durante a transição. Os anéis do piso são detalhes arquitetônicos discretos.

## Arenas e percursos

- **Arena fixa** — as ondas chegam ao mesmo espaço. O Observatório Espiral usa este modo.
- **Percurso contínuo** — a tripulação caminha para pontos sucessivos do mesmo ambiente. A câmera acompanha o deslocamento e revela a próxima área. Terraços da Vigília, Arquipélago das Agulhas e Coroa das Tormentas usam este modo.

## Adicionar um cenário

1. Criar a malha do ambiente no Blender, incluindo piso, elementos laterais e elementos de fundo. Para um percurso, estender a geometria além das três posições de encontro e conferir o enquadramento em cada uma.
2. Exportar o FBX e criar um prefab em `Assets/Resources/Campaign/Arenas/`. Manter a origem do piso em Y = 0 nas coordenadas do Unity. A rota avança no eixo Z positivo.
3. Adicionar uma região a `Assets/Resources/Campaign/regions.json` com `arenaPrefabResource`, os três encontros e `arenaAdvancesBetweenWaves`. Em percursos, configurar `encounterOffsets` em ordem crescente a partir de zero. `encounterLateralOffsets` desloca os pontos no eixo X e `travelBends` curva as duas transições.
4. Adicionar adereços reutilizáveis por `sceneryModules`, quando necessário. Cada módulo referencia um prefab e aceita posição, rotação, escala e repetição com variação determinística.
5. Validar o catálogo com `NacarTravelChecks` e gerar imagens das ondas com `NacarRegionalArenaPreview.RenderTravelProofFromCommandLine`. Conferir também a legibilidade e o desempenho na build Android.

## Trechos reutilizáveis

O prefab `Campaign/Scenery/TrechoTerraço` contém piso e bordas de basalto em 3D. Suas extremidades ficam em Z = -4 e 4, permitindo repetições a cada 8 unidades. A Vigília inclui dois trechos após a geometria principal. A posição e o deslocamento de repetição ficam em `sceneryModules`. Para criar uma rota mais longa, estenda o piso, acrescente marcos laterais e configure os pontos de encontro. Confira as emendas, a altura do piso e a visão da câmera em cada onda.

As Agulhas e a Coroa das Tormentas também têm trechos próprios, com materiais e larguras correspondentes às suas rotas. `TrechoAgulhas` e `TrechoTormentas` podem ser repetidos a cada oito unidades. O Observatório Espiral mantém os encontros na mesma arena. O catálogo define a quantidade de trechos e a posição dos encontros independentemente.

`formationWidthScale` ajusta a formação lateral em passagens estreitas. A profundidade entre os participantes permanece igual.

`NacarRouteSegmentSetup.BuildFromCommandLine` recria o prefab e seus materiais. `NacarRouteSegmentChecks.RunFromCommandLine` verifica as dimensões e os modos do catálogo. Os trechos são uma base reutilizável para novos cenários com identidade visual própria.

Os personagens e os cenários podem crescer por catálogos independentes. Cada cenário novo exige arte, materiais, iluminação e revisão de enquadramento próprios.

## Superfícies

Na Vigília, o gerador Blender cria pedras com bordas chanfradas, juntas de argamassa e frisos de esmalte. `Tools/GenerateVigiliaCloudSea.py` gera o panorama de nuvens em camadas. As ilhas e a arquitetura permanecem em geometria 3D. `NacarVigiliaDetailChecks.RunFromCommandLine` verifica os recursos importados.

`Tools/GenerateMaterialSurfaces.py` gera mapas repetíveis de cor e normal para latão, esmalte, tecido, basalto e couro. Os mapas dos cenários são associados aos materiais no editor. Os personagens com UV recebem cópias compartilhadas dos materiais em tempo de execução. Pele, olhos e cabelo preservam seus materiais autorais. Modelos sem UV mantêm os materiais importados até receberem um mapeamento próprio.

`NacarSurfaceChecks.RunFromCommandLine` verifica os mapas, materiais das arenas e aplicação em um personagem. Os mapas são uma base reutilizável. Desgaste localizado, pinturas e detalhes específicos de cada personagem ainda exigem texturas próprias.
