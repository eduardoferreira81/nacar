# Nácar: Ecos da Corrente

Protótipo Unity de um RPG de coleção e batalhas por turnos, para PC e celular. É um projeto novo, separado do mockup HTML anterior.

## Estado atual

- Versão do editor disponível neste computador: Unity 2021.1.21f1.
- As fichas e probabilidades do elenco ficam em `Assets/Resources/Characters/roster.json`. Cada registro define perfil da habilidade, bônus de barreira e caminhos do retrato e da arte de batalha; a seção `rarities` define nome, chance e elegibilidade à garantia. O recrutamento e a própria tela leem esses valores do catálogo. Adicionar personagens a uma categoria existente não requer editar listas de IDs; categorias com regras de combate diferentes ainda precisam de implementação. No Editor, **Nácar > Produção > Validar elenco** confere IDs, campos, estatísticas, soma e cobertura das chances, raridades/afinidades, compatibilidade de função/perfil, nomes e habilidades repetidos, canais de cor, referências duplicadas e se as duas imagens existem em `Resources`. Novos navegantes podem reutilizar um perfil já implementado; efeitos inéditos ainda exigem uma regra de combate. Os IDs persistidos nos saves locais devem permanecer estáveis; personagens novos entram no fim.
- Revisão de conteúdo (14/12/2026): o validador passou para 15 navegantes, 4 regiões, 30 artes de personagem, 4 panoramas e 7 artes inimigas. Windows compilou com sucesso (138.499.204 bytes); o APK Android tem 32.789.740 bytes, usa `com.nacar.ecosdacorrente` e passou na verificação das assinaturas v1/v2. Não abrimos o player nem instalamos o APK em aparelho.
- Primeiro personagem 3D rigado integrado à batalha: Eshira usa uma malha esquelética com 18 ossos, estados de animação Idle/Cast e execução da pose de Cast pela habilidade especial. O arquivo-fonte gerado no Blender, o script do modelo e o prefab Unity ficam em `Assets/Art/Characters/Eshira/`, `Tools/GenerateEshiraRigged.py` e `Assets/Resources/Characters/Models/`. É um blockout low-poly para validar o pipeline e a deformação; precisa de retrabalho artístico antes de representar o acabamento final. Os outros 14 navegantes continuam como figuras 2.5D.
- Iteração reproduzível do personagem: `Tools/BuildEshiraPipeline.ps1` executa Blender em background, importa FBX e cria o prefab/controller no Unity, renderiza as prévias de arena e verifica conteúdo/rig sem abrir janelas. Blender não grava backups `.blend1` em `Assets`. Os registros de execução ficam no diretório de trabalho `work/nacar-character-pipeline`.
- As regiões da campanha ficam em `Assets/Resources/Campaign/regions.json`; cada ficha indica cenário, nomes e artes dos inimigos e chefe, técnica do primeiro inimigo, habilidade de chefe, escalas e densidade das artes. As fases percorrem o catálogo em ciclo. O validador confere cenários, artes e configurações de combate, então uma nova região pode ser integrada pela ficha e pelos assets.
- Pipeline Built-in para manter compatibilidade com o editor instalado.
- Quinze retratos originais e ilustrações de corpo inteiro para os quinze navegantes; sete artes inimigas e quatro panoramas regionais em `Assets/Resources/`. Catorze navegantes usam imagens como planos 2.5D na arena; Eshira é o primeiro modelo 3D esquelético experimental.
- Estudo experimental da malha 3D de Nemi em `Assets/Art/Studies/NemiMeshStudy/`, com uma folha original de vistas frontal, 3/4, lateral e traseira. A variante de extração 320 em `Assets/Art/Studies/NemiMeshStudy/Iterations/Resolution320/` quase dobrou a geometria, mas não trouxe ganho visual relevante; ficou arquivada como comparação. Os estudos não estão ligados às cenas ou builds e ainda precisam de modelagem limpa, retopologia, rig e animação.
- Coleção de tripulação com retrato em cada entrada, faixa cromática por raridade e leitura em duas linhas de nome, nível, raridade e função; o painel foi compilado e conferido na prévia Windows em janela.
- Moldura de interface original: vidro-marinho, filete de latão e pequenos marcadores de bússola, aplicada à coleção, à ficha do navegante e à convocação com 9-slice responsivo; a aba ativa recebe um marcador no menu inferior. A primeira moldura mais ornamental fica arquivada em `Assets/Art/Studies/UIFrames/`. O recorte do Sprite é 64 px, e a importação Android limita essa textura a 1024 px com compressão HQ.
- A Convocação agora tem a Bússola do Meridiano: altar 3D original com aros de latão e vidro-marinho, núcleo pulsante e pequenas pérolas em órbita. A estrutura é criada uma vez e reutilizada ao redesenhar a tela, evitando cópias acumuladas.
- A lista da tripulação e o códice agora acomodam elencos maiores com rolagem vertical.
- Vertical slice: bastião de menus, equipe, invocação demonstrativa, arsenal, códice e combate por turnos em arena 3D compacta.
- Progressão jogável: XP/nível, seis Rumo (rank), seis graus de Ascensão e cinco de Técnica, com recursos ganhos nas expedições.
- Três origens de tripulação e quatro sintonias próprias; pares da mesma origem recebem +4% de Vida e Ataque, e um trio completo recebe +8%.
- Revelação de personagem com rajada radial, anéis de rota em rotação oposta e fragmentos de corrente que se espalham, coloridos pela raridade obtida.
- A técnica de Nemi agora tem efeito próprio durante o combate: dois meridianos de bússola giram em sentidos opostos, enquanto quatro pérolas de corrente orbitam a personagem durante a cura.
- Duplicatas rendem 12 Pérolas de Maré; 60 Pérolas compram uma rota garantida entre as raridades elegíveis, com prioridade para personagens ainda não descobertos. A troca não avança a garantia do pacote aleatório.
- Convocações agora podem ser compradas em lote: dez rotas custam 1.800 Conchas (10% abaixo das dez chamadas individuais), aplicam a garantia de raridade alta do contador persistente e revelam os dez resultados de uma vez; duplicatas continuam rendendo 12 Pérolas cada.
- O portal mostra quantas chamadas faltam para a próxima garantia de raridade alta; a rolagem preserva as chances por raridade e prioriza navegantes ainda não descobertos dentro da raridade sorteada. Na chamada garantida, usa as proporções configuradas entre as raridades elegíveis à garantia, priorizando rotas ainda inéditas.
- Prévia sem custo disponível apenas na build de desenvolvimento: `NACAR_PREVIEW_REVEAL=1` abre a revelação de Kallun, `NACAR_PREVIEW_BATCH=1` abre uma grade demonstrativa de dez cartas, `NACAR_PREVIEW_ARMORY=1` mostra doze peças demonstrativas equipadas/em bolsa, `NACAR_PREVIEW_RELIC=1` mostra a revelação de uma peça sem tocar nos dados locais, `NACAR_PREVIEW_VICTORY=1` mostra o relatório e `NACAR_PREVIEW_CONTRACT=1` marca o contrato diário como concluído na sessão; `NACAR_PREVIEW_CONTRACT_REWARD=1` combina a recompensa no relatório de vitória. Nenhuma prévia debita moedas nem salva resultados, e builds de lançamento ignoram essas variáveis.
- Quinze navegantes originais em quatro raridades e quatro funções; Sovel recupera vida ao causar dano, Vaelariq adianta o Ritmo dos aliados e Eshira cura a equipe enquanto também adianta o Ritmo.
- Nove clipes de áudio procedurais originais: ambiência em loop, interface, combate, habilidades, abertura de pacotes e vitória.
- Painel de Som acessível pelo cabeçalho, com controles persistentes separados para música/ambiência e efeitos; abrir preferências durante o combate pausa a simulação e retomar restaura a partida.
- Hub e combate com câmera fixa elevada e diagonal. A perspectiva a 40° segue como padrão; há uma build Windows de comparação ortográfica em `Builds/Windows/CameraOrthographicPreview/`. Panoramas acompanham a câmera nas duas cenas e são dimensionados para a projeção ativa.
- Build de desenvolvimento para Windows abrirá em janela redimensionável (1280×720); o build padrão de lançamento continua em tela cheia.
- Interface escala a partir de 1280×720 para manter textos e controles legíveis na janela de desenvolvimento e adaptar os mesmos layouts a telas móveis.
- Tipografia própria incorporada ao jogo: Marcellus nos títulos e Lato nos textos e controles, com as licenças SIL Open Font License incluídas em `Assets/Resources/Fonts/` para que PC e Android usem os mesmos arquivos.
- Figuras originais 2.5D com sombra de contato procedural para melhorar a integração ao piso da arena. Na arena, as figuras de corpo inteiro foram ampliadas para ocupar mais espaço visual frente à arquitetura, sem alterar a câmera nem o enquadramento da tela móvel; agora também respiram e oscilam levemente, cada uma com fase própria.
- Efeitos de combate originais em revisão: arcos de corte, rastros, anéis no piso, partículas de impacto e halos orbitais para golpes, cura e proteção. Especiais de Guardião agora aplicam uma barreira persistente à equipe, representada por dois anéis orbitais ao redor de cada aliado protegido; o efeito desaparece conforme a barreira é consumida.
- Caixas de Relíquias custam 120 Conchas no protótipo e sorteiam peças de quatro raridades para três espaços (Lente, Casco e Selo). O bônus pertence ao navegante equipado; trocar uma peça a devolve à bolsa. A campanha também garante uma peça a cada três primeiras vitórias de fase; repetir uma fase não duplica esse marco. Relíquias dos saves antigos mantêm os bônus de tripulação como legado.
- Bastião com sete marcos arquitetônicos de silhuetas alternadas, lanternas e portal orbital de nácar; os telhados e flâmulas agora usam malhas curvas de tecido com face dupla, e um dos marcos recebeu alvenaria chanfrada para quebrar a repetição de blocos. O piso claro do pátio aparece acima da ilha, com anéis e marcas de bússola.
- Luz direcional do mundo com sombras suaves para separar construções, piso e adereços; no Android, o perfil de qualidade médio mantém sombras em modo econômico.
- Catorze navegantes e sete artes inimigas originais aparecem na batalha como figuras 2.5D; Eshira usa o primeiro modelo 3D rigado experimental. O Bastião ainda mostra a tripulação com figuras 2.5D e repouso sutil; a arquitetura do cenário continua em blockout procedural.
- O capitão da equipe recebe no Bastião uma aura de repouso original: dois meridianos de nácar e quatro pérolas de corrente orbitais, coordenados com as cores do navegante.
- Ao trocar os integrantes na tela Tripulação, a formação ilustrada do Bastião acompanha a equipe salva.
- Importação multiplataforma das figuras: o PC mantém as dimensões-fonte; Android usa limite de 1024 px no lado maior, compressão de textura e transparência preservada.
- Arena com piso modular, plataforma suspensa, pátio central, arcada, pilares e bandeiras à frente do panorama regional.
- Cada região tem marcos 3D próprios na arena: meridiano solar, agulhas basálticas suspensas, coroa ionizada ou instrumento zenital com lentes orbitais. O cenário alterna esses conjuntos por fase, mantém o centro de combate livre e oculta a decoração de arena na tela de Convocação.
- O Observatório Espiral amplia o ciclo da campanha após as três regiões iniciais. Seu panorama mostra um observatório de nácar suspenso sobre nuvens; a arena adiciona instrumento zenital e lentes orbitais. Eshira, que chega do Observatório, reforça o Círculo da Vigília: sua habilidade cura a tripulação e adianta em 24 pontos o Ritmo dos outros aliados vivos.
- Arena recebeu uma textura original tileable de pedra nacarada, aplicada às placas e à plataforma circular central em quatro variações cromáticas; a importação usa mipmaps e repetição no PC e limita a textura a 1024 px no Android.
- Expedições agora têm três ondas contínuas, inimigos mais resistentes e fortes nas ondas seguintes, recuperação parcial entre ondas e recompensa de conclusão apenas na última.
- Na terceira onda, o chefe anuncia uma habilidade de área; cada aliado vivo no momento do aviso recebe uma ação para responder antes da descarga (ou deixa de contar se for derrotado). Barreiras absorvem o dano. Cada região define o nome, o aviso e a força do golpe em `regions.json`.
- A partir da segunda onda, o primeiro inimigo de cada região usa uma técnica própria em intervalos: Fenda de Sal atravessa parte das barreiras, Arrasto de Bruma reduz a iniciativa de um aliado, e Arco de Íon atinge a equipe com dano menor em área.
- Afinidades agora influenciam dano de navegantes e inimigos: Bruma > Nácar > Aurora > Vento > Bruma. Vantagem concede +20% e resistência reduz −15%; o HUD mostra a afinidade do alvo e o resultado para o navegante ativo. As afinidades dos inimigos e chefes são definidas por região em `regions.json`.
- O aviso também tem leitura na arena: um selo de dois meridianos pulsa sobre o chefe durante a carga; a descarga solta um pulso com a cor da região em cada aliado atingido.
- Ritmo da Corrente: medidores de iniciativa sobem conforme a Velocidade de aliados e inimigos; quem alcança 100% age, com o excedente definindo a prioridade. Os turnos se intercalam, unidades derrotadas saem da iniciativa e o HUD mostra o progresso e a Velocidade da tripulação.
- Eloa aplica Arrasto para atrasar o próximo turno de um inimigo; Ruun causa Ruptura do Casco, que aumenta o dano recebido por duas ações. A barra do alvo mostra os estados ativos, enquanto as barreiras dos Guardiões continuam absorvendo dano.
- Combate oferece alternância manual/automática. No automático, a tripulação reserva cura e barreiras para quando são úteis; a prioridade de alvo (Brecha, Menor Vida ou Próximo Turno) pode ser alternada no painel e fica salva no dispositivo. Eloa evita reaplicar Arrasto enquanto ele estiver ativo.
- Cada tentativa consome 3 pontos de Energia de um máximo de 20; 1 ponto retorna a cada 10 minutos, com estado salvo localmente. A tela de vitória mostra estrelas conforme os sobreviventes; a melhor nota fica salva por fase e cada estrela nova concede 3 Pérolas uma única vez. O relatório discrimina Conchas, XP, materiais, Pérolas, progresso do próximo marco de equipamento e a peça garantida na terceira fase; o jogador escolhe a próxima fase, repetir, trocar a equipe ou voltar ao Bastião.
- O Contrato da Jornada é diário e persistente: a primeira expedição vencida no dia concede +60 Conchas e +1 Selo além das recompensas normais; o Bastião marca o contrato como concluído até a próxima data local.
- O quadro da Jornada reúne a expedição diária, uma convocação e uma melhoria de navegante. As duas últimas tarefas concedem recursos resgatáveis; progresso e resgates ficam salvos e renovam na data local seguinte.
- No Bastião, o cartão da Jornada e os dados da Expedição tiveram texto e espaçamento reorganizados para caber melhor na janela de desenvolvimento 1280×720, sem sobrepor os botões.
- Três regiões visuais percorrem o ciclo da campanha: Terraços da Vigília, Arquipélago das Agulhas e Coroa das Tormentas. Cada uma tem panorama e dupla de inimigos próprios, com uma variante de chefe na terceira onda.
- Novo panorama original do arquipélago suspenso aplicado como fundo da arena de combate, mantendo os combatentes e o piso em 3D à frente.
- Na câmera fixa de combate, todo o elenco (14 navegantes e 6 inimigos) usa ilustrações originais de corpo inteiro como figuras 2.5D. A equipe ativa também aparece no Bastião, em escala maior e com balanço e respiração discretos. As figuras de combate foram ampliadas em cerca de 15–18% para melhorar a leitura de silhueta.
- Executável Windows x64 de desenvolvimento recompilado com Sovel, a coleção rolável, o Ritmo da Corrente e os novos estados de combate; abre em janela redimensionável em `Builds/Windows/Development/NacarEcos.exe`. A versão padrão de lançamento segue em tela cheia.
- APK Android recompilado com os mesmos conteúdos em `Builds/Android/NacarEcos.apk`, identificado como `com.nacar.ecosdacorrente`; assinatura v1/v2 e identificador conferidos pelo script de build.
- A prévia de impacto para Windows fica em `Builds/Windows/CombatPolishPreview/NacarEcos.exe`; ela usa janela de desenvolvimento e contém barreiras orbitais persistentes, impactos com absorção, pulsos de suporte ampliados, figuras de combate maiores e animação sutil de repouso. O executável Windows e o APK Android acompanham essa versão.
- A prévia da economia de relíquias para Windows fica em `Builds/Windows/EconomyPreview/NacarEcos.exe`.
- Pagamentos reais, conta online, sincronização e serviços de produção ainda não fazem parte desta primeira etapa.

## Estado visual e Android

O protótipo constrói o piso, a arcada, a plataforma e os adereços da arena em 3D. Heróis e inimigos aparecem como ilustrações recortadas em planos no espaço 3D (2.5D), com sombra e movimento sutil; a equipe ativa também aparece no Bastião. A ficha de coleção mostra a arte de corpo inteiro do navegante selecionado. Ainda faltam modelos finais 3D, rig, animação esquelética e materiais de produção. A arquitetura do Bastião continua em blockout.

O fundo muda conforme a tela: o Bastião e o combate usam cenas 3D com panoramas regionais; equipe, arsenal e códice usam uma imagem de ambiente 2D. A Convocação agora deixa a arena 3D visível atrás do portal e usa uma câmera dedicada; isso evita que o fundo 2D opaco cubra o altar. Os adereços laterais do cenário de combate são ocultados nessa tela para manter o foco no recrutamento. A mensagem de interface persistente também foi movida para fora da árvore de elementos que é recriada ao trocar de página, eliminando a exceção de referência nula observada na navegação. Os arquivos do press kit também são imagens promocionais estáticas — não são os modelos jogáveis. A camada sonora usa arquivos WAV originais gerados para este projeto: ambiência contínua, cliques, ataques, impacto, cura, barreira, habilidade, revelação de pacote e vitória. O áudio ainda precisa de revisão em aparelhos reais. Multiplayer ainda não foi adicionado.

O APK atualizado foi conferido com `apksigner` e `aapt`; ele usa assinatura local de desenvolvimento e ainda não foi instalado nem verificado em aparelho, portanto não é uma versão de distribuição. As figuras 2.5D mantêm resolução de fonte no PC e recebem limite de 1024 px no lado maior, compressão e alfa preservado no Android. O APK atual tem 31.179.636 bytes. O script fixa o Java 8 escolhido para o SDK e fornece a truststore local sem desativar a validação HTTPS. A compilação Android exporta um projeto Gradle e o script `Tools/BuildAndroid.ps1` produz e verifica o APK. Nesta máquina, o script mantém uma cópia de trabalho do Java 8 em `work/unity-jdk8-nacar` e usa a truststore local em `work/java8-avast-truststore`, porque o antivírus intercepta o TLS do repositório Google. A validação HTTPS permanece ativa. A mesma rotina funciona sem essa truststore em ambientes com a cadeia de certificados padrão acessível, desde que o script seja configurado para essa máquina.

## Abrir

1. No Unity Hub, adicione esta pasta como projeto existente.
2. Abra com Unity 2021.1.21f1.
3. Abra a cena `Assets/Scenes/VerticalSlice.unity` e pressione Play.
4. Para desenvolvimento, gere **Nácar > Build > Windows x64 (Development Window)**; o executável abre em janela redimensionável em `Builds/Windows/Development/NacarEcos.exe`. Há prévias separadas de efeitos, impacto, economia e projeção ortográfica em `Builds/Windows/CombatFxPreview/`, `Builds/Windows/CombatPolishPreview/`, `Builds/Windows/EconomyPreview/` e `Builds/Windows/CameraOrthographicPreview/`. O arquivo `Abrir - Camera Ortografica.cmd` ativa a projeção ortográfica nessa prévia. **Nácar > Build > Windows x64** continua gerando a versão de lançamento em tela cheia.
5. Para reconstruir o APK neste computador, execute `Tools/BuildAndroid.ps1` no PowerShell. O menu **Nácar > Build > Android Gradle project** apenas exporta o projeto intermediário.

## Direção visual

O press kit é a referência de acabamento e atmosfera, não uma captura literal do jogo rodando: a imagem promocional é uma composição estática com modelo, luz e efeitos preparados para aquela pose. O objetivo de produção de Nácar é chegar a esse nível de presença com personagens 3D originais rigados, animações próprias, materiais, iluminação e efeitos por habilidade. A build atual combina ilustrações 2.5D originais na arena e no Bastião, arquitetura procedural em blockout e efeitos em tempo real ainda simples; o visual final e os efeitos da arte promocional ainda estão em produção.

O estudo de key art de Nemi abaixo concretiza esse alvo para a identidade de Nácar: iluminação de recorte, materiais de tecido, latão e nácar, e magia de maré em torno do cajado. É uma imagem promocional/conceitual estática, não uma captura de gameplay nem um modelo pronto para animar. A produção ainda precisa transformar o desenho em malha limpa, rig, animações e efeitos executados em tempo real.

Esse key art agora aparece na ficha de Nemi dentro da Coleção. A cena de batalha continua usando a arte 2.5D de combate, e não essa imagem promocional.

![Estudo de key art 3D de Nemi usado na ficha de Coleção](Assets/Resources/Characters/nemi-tide-cartographer-keyart-v01.png)

## Evolução no protótipo

Treinar custa Conchas e concede XP. Cada Rumo tem dez níveis; ao atingir o limite, promoção consome Núcleos de Eco e Conchas, aumenta atributos-base e reinicia o nível. Ascensão exige nível 5, consome Bruma de Maré e Conchas, e aumenta vida/ataque. Técnicas sobem separadamente com Selos de Corrente e Conchas. A ficha apresenta barras das três trilhas e mostra os custos antes da ação. Vitórias entregam XP à tripulação e uma unidade de cada material de evolução. Os custos e limites são valores provisórios de balanceamento para testar o ciclo, sem monetização real.

As Caixas de Relíquias agora concedem peças de equipamento guardadas na bolsa e exibem uma revelação individual com raridade, espaço e atributos. Cada peça ocupa um espaço (Lente, Casco ou Selo), pode ser equipada num navegante e substitui a peça anterior do mesmo espaço, que volta à bolsa. Seus atributos passam a beneficiar somente o personagem equipado; dados de saves antigos são migrados como bônus legados para preservar a progressão. A oficina mostra o navegante selecionado, os bônus e a ação de equipar/remover; o inventário é rolável para acomodar novas peças. O custo de 120 Conchas e as probabilidades continuam sendo valores de protótipo, sem compra com dinheiro real.

O mundo é um arquipélago fantástico suspenso entre nuvens. O jogo usa cenários de batalha separados e uma tela de bastião que funciona como hub de menus. A câmera deve ter leitura isométrica elevada, mostrando profundidade, os dois grupos, os efeitos e a arquitetura sem transformar o jogo em mundo aberto. A projeção atual a 40° ainda é provisória. A arena de protótipo agora tem piso em placas, anéis de bússola, arcos curvos, balizadores e lanternas em vidro-marinho; a composição segue procedural e ainda precisa de materiais, modelos e animações de produção.

A arte conceitual inicial usa nácar, tecido de vela, cordas e latão gasto. A arena 3D usa câmera fixa de perspectiva a 40°, elevada em três quartos, terreno modular e marcos arquitetônicos legíveis em telas pequenas. Os personagens aparecem como ilustrações 2.5D originais; ainda não são modelos rigados de produção.

O novo conceito da arena dos Terraços da Vigília define uma referência de produção: piso de nácar em círculos largos, lanternas de latão, arcos de vela e espaço central limpo para a batalha. É arte conceitual gerada para Nácar; ainda não é um cenário 3D integrado ao jogo.

![Conceito original da arena dos Terraços da Vigília](Assets/Art/Concepts/terraces-vigil-battle-arena-concept-v01.png)

O combate já combina avanços de personagem, arcos de energia, anéis no piso, halos e partículas. A prévia de impacto acrescenta tremor de câmera curto e números de dano que flutuam acima dos alvos; esses efeitos são uma fundação de protótipo, ainda abaixo do acabamento de uma arte promocional de RAID. Modelos 3D rigados, animações próprias, iluminação de personagem e efeitos de habilidade distintos continuam sendo etapas necessárias para chegar ao nível visual planejado.

## Pesquisa

O documento `DesignResearch.md` reúne a análise pública de RAID, o recorte visual observado em gameplay real e os preços brasileiros publicados na App Store.






## Build de desenvolvimento (11/12/2026)

A Convocação recebeu a Bússola do Meridiano animada e a criação do cenário deixou de duplicar objetos ao redesenhar a tela. A build Windows de desenvolvimento foi compilada em modo janela no projeto isolado; Unity reportou sucesso com 124.825.776 bytes. O mesmo conteúdo foi copiado para a prévia de câmera ortográfica. A build Android foi exportada e montada com Gradle; o APK tem 29.573.346 bytes e passou na verificação das assinaturas v1/v2 e do identificador do pacote. Nenhum player foi iniciado ou instalado em aparelho durante a compilação, mantendo a tela e os controles livres.

## Revisão visual da Convocação (14/12/2026)

A renderização off-screen da tela completa revelou que o fundo 2D opaco escondia o altar 3D, apesar de o rótulo aparecer. A Convocação agora mostra o cenário real da arena, com câmera própria e sem os adereços de combate nas bordas. Também separamos os botões de convocação individual e caixa de relíquias, que antes se sobrepunham. No rodapé, corrigimos a cor de cada aba: o tom era multiplicado duas vezes e deixava os botões quase pretos; agora a seleção se destaca sem perder a paleta do jogo. A imagem abaixo foi renderizada no Editor com a geometria, os materiais e os elementos de interface do projeto; é uma conferência off-screen de composição, não uma captura do jogo em execução. O movimento animado e a interação dos botões ainda precisam de revisão no player.

![Render off-screen da tela completa de Convocação](../../work/ArtProof/UI/nacar-summon-fullscreen-preview.png)

Para esta revisão, a build Windows em janela foi recompilada; Unity reportou sucesso com 124.827.236 bytes. O APK Android foi recompilado, tem 29.573.346 bytes e passou na verificação de assinatura v1/v2 e do identificador `com.nacar.ecosdacorrente`. Nenhum dos dois players foi aberto e o APK não foi instalado num aparelho.
