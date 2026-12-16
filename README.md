# Nácar: Ecos da Corrente

As reações de impacto inclinam o tronco para longe do atacante no plano horizontal. A direção acompanha a posição relativa dos combatentes. `NacarImpactChecks.RunFromCommandLine` verifica o recuo em várias direções e a restauração dos ossos.

## Movimento da câmera

Em Preferências, Movimento de câmera reduzido desativa tremores de impacto e closes de chefes. A câmera ainda acompanha o percurso, com orientação fixa e sem a elevação adicional. A preferência é local. O impacto normal usa um deslocamento temporário sobre a câmera de combate. `NacarCameraImpactChecks.RunFromCommandLine` verifica os limites do efeito e os extremos do percurso.

## Fragmentos de rota

No Códice, selecione um navegante ainda não recrutado e escolha Rastrear fragmentos. Vitórias de campanha concedem um fragmento por conclusão e Caçadas concedem dois. Conclusões instantâneas contam individualmente. A troca de alvo preserva os fragmentos anteriores. São necessários 10, 15, 20 ou 30 fragmentos conforme a raridade. O recrutamento por fragmentos preserva o contador de convocação. Ao obter o navegante por outro caminho, seus fragmentos são encerrados. As quantidades são valores iniciais de balanceamento. `NacarFragmentHuntChecks.RunFromCommandLine` verifica as regras.

## Confirmação da Loja

A confirmação mostra o saldo de Pérolas e a energia recebida. A energia comprada pode exceder a recarga natural de 20 e fica disponível até ser usada. A reserva aceita até 99 pontos e bloqueia compras que não caibam integralmente.

## Filtros do Arsenal

O Arsenal permite filtrar a bolsa, o navegante selecionado e os espaços Lente, Casco e Selo. A ordem pode usar aquisição, raridade, grau ou velocidade. Equipar, aprimorar e desmontar preservam o índice original da peça. `NacarRelicInventoryChecks.RunFromCommandLine` verifica a seleção e a ordenação.

## Prioridades do combate automático

Finalizar prioriza golpes básicos capazes de derrotar um alvo, usando o tempo até a ação inimiga como desempate. Próximo turno considera os medidores e velocidades. A previsão de dano inclui a passiva do navegante. As regras ficam em `NacarAutoTargetRules` e são verificadas por `NacarAutoTargetChecks.RunFromCommandLine`.

## Treino em lote

Na Tripulação, o treino permite escolher até dez sessões. A confirmação mostra o custo, a XP retida e o nível resultante. A quantidade disponível considera o saldo e o limite do Rumo. `NacarTrainingChecks.RunFromCommandLine` verifica os limites e a aplicação de XP.

## UVs dos modelos

O gerador compartilhado aplica projeção por faces quando a malha não possui UVs utilizáveis. `Tools/CharacterSurfaceUV.py` preserva a topologia e os pesos do rig. O Guardião de Sal foi regenerado com UVs para receber os materiais de superfície. `NacarSurfaceChecks.RunFromCommandLine` verifica os UVs dos prefabs rigados. A projeção pode apresentar emendas nas bordas e ainda requer revisão artística em close.

## Caminhada nos percursos

A orientação dos navegantes acompanha a tangente da curva e a cadência usa a distância percorrida. Um único integrante da formação marca os passos sonoros para evitar sobreposição. `footstepSurface` seleciona o som regional de pedra, ardósia ou tempestade. Os sons são gerados por `Tools/GenerateTravelFootsteps.py`. A caminhada continua procedural e ainda não ajusta os pés ao relevo.

## Comparação de formação

Na coleção, selecione um navegante fora da equipe e use Comparar e adicionar. A tela permite escolher a vaga e consultar vida, ataque, velocidade e a mudança na ressonância de facção antes de confirmar. `NacarFormationComparisonChecks.RunFromCommandLine` verifica a projeção e os bônus.

## Intenções inimigas

A interface de combate exibe a ação e o alvo previstos para cada inimigo conforme o estado atual. Vida, barreiras, Ritmo e recargas podem mudar a previsão antes do turno inimigo. O resolvedor e a previsão compartilham `NacarEnemyIntent`. `NacarEnemyIntentChecks.RunFromCommandLine` verifica decisões, alvos e recargas.

## Recrutamento pelo códice

O códice permite recrutar um navegante específico com Pérolas de Maré. Os custos são 40 para Vela, 70 para Cardume, 120 para Maré e 240 para Aurora. A confirmação mostra o saldo e impede compras duplicadas ou sem saldo. O recrutamento direto preserva a contagem de chamadas da garantia. `NacarRecruitExchangeChecks.RunFromCommandLine` verifica as regras.

## Contratos de Caçada

Cada Caçada permite escolher Rota livre ou um dos três contratos. Corrente rápida antecipa a iniciativa inimiga, Águas escassas reduz a recuperação entre ondas e Cerco do arauto aumenta o dano da descarga do chefe. Contratos concedem 20% mais Conchas. A condição escolhida acompanha o checkpoint da batalha. `NacarHuntContractChecks` verifica as regras e a entrada de iniciativa.

## Movimento de ataque

O combate combina a animação dos modelos rigados com uma pose procedural de preparação, impacto e recuperação. A direção acompanha o alvo e os ossos são restaurados antes da próxima avaliação. Modelos sem os ossos esperados mantêm a animação original. `NacarAttackPoseChecks` verifica a curva, o rig e a restauração e gera prévias do Brann.

## Passivas dos navegantes

Cada navegante possui uma passiva descrita na ficha e no códice. As regras incluem bônus contra alvos com vida cheia ou casco rompido, dano com pouca vida, críticos ampliados, cura de aliados feridos, barreiras reforçadas e resistência com pouca vida. Os perfis ficam em `Assets/Resources/Characters/roster.json`. `NacarPassiveChecks.RunFromCommandLine` verifica os limites das regras.

## Seleção de aliados

No combate manual, técnicas de cura individual permitem escolher um aliado ferido. Técnicas de resgate permitem escolher entre os aliados caídos enquanto o resgate estiver disponível. Cancelar mantém o turno. O combate automático continua escolhendo o alvo pelas regras de prioridade. `NacarSupportTargetChecks.RunFromCommandLine` verifica os critérios de seleção.

## Conclusões instantâneas em lote

Fases concluídas com três estrelas permitem selecionar até cinco conclusões por vez, conforme a energia disponível. Cada conclusão consome energia e concede suas recompensas. O contrato diário e os prêmios de novas estrelas são contabilizados uma única vez. O relatório reúne os recursos e a experiência recebidos.

O catálogo atual contém 17 navegantes. Liora usa Rumo do Vendaval para ganhar Ritmo após atacar; Brann usa Bigorna de Guarda para proteger o aliado com menor proporção de vida. As artes novas de combate são recortes 2.5D e os retratos são derivados desses recortes. Os modelos rigados continuam sendo produzidos separadamente.

Protótipo Unity de um RPG de coleção e batalhas por turnos, para PC e celular. É um projeto novo, separado do mockup HTML anterior.

## Estado atual

O combate exibe uma previsão de seis turnos calculada com as regras reais de iniciativa. A previsão considera a velocidade atual e pode mudar após habilidades. Barras sobre os combatentes mostram vida e barreira. `NacarCombatChecks.RunFromCommandLine` verifica a previsão sem modificar os medidores reais. `NacarBattleHudPreview.RenderFromCommandLine` gera uma prévia da interface.

A câmera de combate aplica correção de cor regional, suavização leve de bordas e vinheta discreta. A interface permanece em resolução nativa. A opção Cor de combate nas preferências desativa o efeito e persiste localmente. Modelos 3D recebem sombras suaves de contato. `NacarBattleGradeChecks.RunFromCommandLine` verifica a saída do shader e a desativação com um dispositivo gráfico disponível.

Na revelação de dez rotas, selecione um cartão para consultar título, técnica e atributos. O botão de tripulação abre o navegante selecionado quando ele é novo. A seleção inicial destaca a primeira descoberta. `NacarRevealChecks.RunFromCommandLine` verifica os limites da seleção.

### Áudio das técnicas

Os perfis de habilidade usam efeitos estéreo originais sintetizados por `Tools/GenerateSkillAudio.py`. As preferências oferecem volume separado para técnicas e uma amostra para audição. `NacarSkillAudioChecks.RunFromCommandLine` verifica os recursos de cada navegante.

### Efeitos de combate

As técnicas ofensivas usam trajetórias em arco, pulso, espiral ou fratura conforme o perfil. Pérolas luminosas percorrem a trajetória durante a técnica. `NacarStrikeChecks.RunFromCommandLine` verifica os extremos e a validade das curvas.

### Caçadas

O Bastião oferece Caçadas repetíveis em cada região desbloqueada. Cada região tem cinco graus, liberados em sequência por vitória. Graus maiores aumentam vida e dano inimigos e concedem mais Conchas e Núcleos. A campanha mantém sua fase e estrelas ao participar de uma Caçada. Os graus vencidos são salvos localmente. `NacarHuntChecks.RunFromCommandLine` verifica as regras e a integração com a vida dos inimigos.

### Equipamento

Relíquias ocupam os espaços Lente, Casco e Selo. Selos concedem velocidade conforme a raridade, influenciando a iniciativa. Duas peças da mesma raridade concedem 3% de vida e três concedem também 6% de ataque. O save v4 preserva velocidade e lê equipamentos v3 com velocidade zero. As regras e a migração têm verificação em `NacarEquipmentChecks.RunFromCommandLine`.

### Cenários de campanha

Cada região pode usar um cenário 3D contínuo ou uma arena fixa. Nas regiões com avanço, a câmera e a formação percorrem o mesmo mundo entre as ondas. O Observatório Espiral permanece no mesmo lugar.

O horizonte possui três camadas de geometria com cores e brilho ajustados à distância. `NacarRegionalArenaPreview.RenderHorizonFromCommandLine` renderiza as quatro regiões para revisão visual em segundo plano.

As sete rotas de cada região têm formações e multiplicadores de vida próprios. O atlas mostra os mesmos inimigos que aparecem no combate. Guardiões em qualquer um dos dois espaços podem usar a técnica regional, com recarga individual. `NacarRouteChecks.RunFromCommandLine` verifica as formações das quatro regiões.

As quatro regiões têm partículas ambientais em espaço 3D nas margens da rota. Cor e movimento variam por região. Os emissores são pausados quando a região fica oculta e retomados quando ela reaparece. A verificação `NacarAtmosphereChecks.RunFromCommandLine` confere os perfis, os limites laterais e a retomada.

O catálogo `Assets/Resources/Campaign/regions.json` define `arenaPrefabResource`, `arenaAdvancesBetweenWaves` e os três `encounterOffsets` em unidades do mundo no eixo Z. O primeiro deslocamento é zero. O campo opcional `sceneryModules` permite posicionar prefabs reutilizáveis com `resource`, `position`, `rotation` em graus e `scale` uniforme. Os caminhos são relativos a Resources e dispensam a extensão.

As Agulhas já usam os módulos 3D AgulhaCristalina e ArcoQuebrado. Os prefabs ficam em `Assets/Resources/Campaign/Scenery` e podem ser recriados pelo menu Nácar/Cenários/Gerar módulos das Agulhas no editor. Para adicionar um cenário, crie seu prefab, registre a região e defina os pontos de encontro compatíveis com o comprimento do ambiente. O céu panorâmico distante continua separado da geometria jogável.

- Versão do editor disponível neste computador: Unity 2021.1.21f1.
- As fichas e probabilidades do elenco ficam em `Assets/Resources/Characters/roster.json`. Cada registro define perfil da habilidade, bônus de barreira e caminhos do retrato e da arte de batalha; a seção `rarities` define nome, chance e elegibilidade à garantia. O recrutamento e a própria tela leem esses valores do catálogo. Adicionar personagens a uma categoria existente não requer editar listas de IDs; categorias com regras de combate diferentes ainda precisam de implementação. No Editor, **Nácar > Produção > Validar elenco** confere IDs, campos, estatísticas, soma e cobertura das chances, raridades/afinidades, compatibilidade de função/perfil, nomes e habilidades repetidos, canais de cor, referências duplicadas e se as duas imagens existem em `Resources`. Novos navegantes podem reutilizar um perfil já implementado; efeitos inéditos ainda exigem uma regra de combate. Os IDs persistidos nos saves locais devem permanecer estáveis; personagens novos entram no fim.
- Revisão de conteúdo (14/12/2026): o validador passou para 15 navegantes, 4 regiões, 30 artes de personagem, 4 panoramas e 7 artes inimigas. A build Windows de desenvolvimento compilou com sucesso (140.838.784 bytes); o APK Android tem 33.900.038 bytes, usa `com.nacar.ecosdacorrente` e passou na verificação das assinaturas v1/v2. Os builds foram gerados sem abrir a interface do player nem instalar o APK em aparelho.
- Primeiro personagem 3D rigado integrado à batalha: Eshira usa uma malha esquelética com 18 ossos, estados de animação Idle/Cast e execução da pose de Cast pela habilidade especial. O arquivo-fonte gerado no Blender, o script do modelo e o prefab Unity ficam em `Assets/Art/Characters/Eshira/`, `Tools/GenerateEshiraRigged.py` e `Assets/Resources/Characters/Models/`. É um blockout low-poly para validar o pipeline e a deformação; precisa de retrabalho artístico antes de representar o acabamento final. Os outros 14 navegantes continuam como figuras 2.5D.
- Iteração reproduzível do personagem: `Tools/BuildEshiraPipeline.ps1` executa Blender em background, importa FBX e cria o prefab/controller no Unity, renderiza as prévias de arena e verifica conteúdo/rig sem abrir janelas. Blender não grava backups `.blend1` em `Assets`. Os registros de execução ficam no diretório de trabalho `work/nacar-character-pipeline`.
- Revisão de silhueta da Eshira: mechas longas, manto assimétrico fechado e faixas de seda cruzadas com costura em relevo. A renderização isolada foi conferida antes de atualizar as builds; continua um modelo geométrico estilizado de protótipo e não é a arte final de personagem.
- As regiões da campanha ficam em `Assets/Resources/Campaign/regions.json`. As quatro regiões têm prefabs 3D próprios em `Assets/Resources/Campaign/Arenas/` e fontes Blender/FBX em `Assets/Art/Environments/`. Terraços da Vigília, Arquipélago das Agulhas e Coroa das Tormentas avançam câmera e formação entre ondas; Observatório Espiral mantém a arena fixa. Os ambientes são primeiros passes de composição, ainda precisam de acabamento artístico. Os scripts em `Tools/Generate*Arena*` regeneram as fontes; os scripts de editor correspondentes criam os prefabs e materiais. O céu panorâmico é uma camada distante de iluminação visual; arquitetura, piso e ilhas são geometria 3D.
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
- Hub e combate usam câmeras próprias. A câmera padrão da batalha usa perspectiva com FOV de 28° e inclinação de cerca de 22°. Após comparar o build com uma batalha real do RAID, recuei a câmera aproximadamente 30% ao longo do mesmo eixo diagonal para dar mais espaço aos combatentes e ao cenário; a nova build Windows foi conferida em 1280×720 e agora mostra os navegantes em escala próxima à captura do RAID. Na interface, o nome da fase e a previsão de turnos usam uma camada de combate desenhada acima do cabeçalho; o saldo de moedas fica oculto durante as ações e retorna no resultado. A intenção do alvo selecionado permanece no painel de ação. As observações da batalha de referência estão em `DesignRaidObservations.md`. A comparação ortográfica continua em `Builds/Windows/CameraOrthographicPreview/`. O combate usa um salão 3D contínuo em blockout, sem panorama 2D; os panoramas ficam em telas de hub e apresentação.
- Build de desenvolvimento para Windows abrirá em janela redimensionável (1280×720); o build padrão de lançamento continua em tela cheia.
- Interface escala a partir de 1280×720 para manter textos e controles legíveis na janela de desenvolvimento e adaptar os mesmos layouts a telas móveis.
- Tipografia própria incorporada ao jogo: Marcellus nos títulos e Lato nos textos e controles, com as licenças SIL Open Font License incluídas em `Assets/Resources/Fonts/` para que PC e Android usem os mesmos arquivos.
- Figuras originais 2.5D com sombra de contato procedural para melhorar a integração ao piso da arena. Na arena, as figuras de corpo inteiro foram ampliadas para ocupar mais espaço visual frente à arquitetura, sem alterar a câmera nem o enquadramento da tela móvel; agora também respiram e oscilam levemente, cada uma com fase própria.
- Efeitos de combate originais em revisão: arcos de corte, rastros, anéis no piso, partículas de impacto e halos orbitais para golpes, cura e proteção. Especiais de Guardião agora aplicam uma barreira persistente à equipe, representada por dois anéis orbitais ao redor de cada aliado protegido; o efeito desaparece conforme a barreira é consumida.
- Caixas de Relíquias custam 120 Conchas no protótipo e sorteiam peças de quatro raridades para três espaços (Lente, Casco e Selo). O bônus pertence ao navegante equipado; trocar uma peça a devolve à bolsa. A campanha também garante uma peça a cada três primeiras vitórias de fase; repetir uma fase não duplica esse marco. Relíquias dos saves antigos mantêm os bônus de tripulação como legado.
- Bastião com sete marcos arquitetônicos de silhuetas alternadas, lanternas e portal orbital de nácar; os telhados e flâmulas agora usam malhas curvas de tecido com face dupla, e um dos marcos recebeu alvenaria chanfrada para quebrar a repetição de blocos. O piso claro do pátio aparece acima da ilha, com anéis e marcas de bússola.
- Luz direcional do mundo com sombras suaves para separar construções, piso e adereços; no Android, o perfil de qualidade médio mantém sombras em modo econômico.
- Os 17 navegantes têm modelos 3D rigados próprios para combate e para o Bastião. A formação do Bastião usa os mesmos modelos e animações de repouso. A arquitetura do Bastião continua em protótipo procedural e os modelos ainda precisam de acabamento artístico.
- O capitão da equipe recebe no Bastião uma aura de repouso original: dois meridianos de nácar e quatro pérolas de corrente orbitais, coordenados com as cores do navegante.
- Ao trocar os integrantes na tela Tripulação, a formação 3D do Bastião acompanha a equipe salva.
- Importação multiplataforma das figuras: o PC mantém as dimensões-fonte; Android usa limite de 1024 px no lado maior, compressão de textura e transparência preservada.
- Arena de combate convertida de plataforma suspensa com panorama para salão 3D contínuo: piso modular até o fundo, paredes laterais e parede de fundo, pilares e portais regionais.
- Cada região tem marcos 3D próprios na arena: meridiano solar, agulhas basálticas suspensas, coroa ionizada ou instrumento zenital com lentes orbitais. O cenário alterna esses conjuntos por fase, mantém o centro de combate livre e oculta a decoração de arena na tela de Convocação.
- O Observatório Espiral amplia o ciclo da campanha após as três regiões iniciais. Seu panorama mostra um observatório de nácar suspenso sobre nuvens; a arena adiciona instrumento zenital e lentes orbitais. Eshira, que chega do Observatório, reforça o Círculo da Vigília: sua habilidade cura a tripulação e adianta em 24 pontos o Ritmo dos outros aliados vivos.
- A textura original tileable de pedra nacarada agora cobre as placas do salão contínuo em quatro variações cromáticas; a importação usa mipmaps e repetição no PC e limita a textura a 1024 px no Android.
- Expedições agora têm três ondas contínuas, inimigos mais resistentes e fortes nas ondas seguintes, recuperação parcial entre ondas e recompensa de conclusão apenas na última.
- Na terceira onda, o chefe anuncia uma habilidade de área; cada aliado vivo no momento do aviso recebe uma ação para responder antes da descarga (ou deixa de contar se for derrotado). Barreiras absorvem o dano. Cada região define o nome, o aviso e a força do golpe em `regions.json`.
- A partir da segunda onda, o primeiro inimigo de cada região usa uma técnica própria em intervalos: Fenda de Sal atravessa parte das barreiras, Arrasto de Bruma reduz a iniciativa de um aliado, e Arco de Íon atinge a equipe com dano menor em área.
- Afinidades agora influenciam dano de navegantes e inimigos: Bruma > Nácar > Aurora > Vento > Bruma. Vantagem concede +20% e resistência reduz −15%; o HUD mostra a afinidade do alvo e o resultado para o navegante ativo. As afinidades dos inimigos e chefes são definidas por região em `regions.json`.
- O aviso também tem leitura na arena: um selo de dois meridianos pulsa sobre o chefe durante a carga; a descarga solta um pulso com a cor da região em cada aliado atingido.
- Ritmo da Corrente: medidores de iniciativa sobem conforme a Velocidade de aliados e inimigos; quem alcança 100% age, com o excedente definindo a prioridade. Os turnos se intercalam, unidades derrotadas saem da iniciativa e o HUD mostra o progresso e a Velocidade da tripulação.
- Eloa aplica Arrasto para atrasar o próximo turno de um inimigo; Ruun causa Ruptura do Casco, que aumenta o dano recebido por duas ações. A barra do alvo mostra os estados ativos, enquanto as barreiras dos Guardiões continuam absorvendo dano.
- Combate oferece alternância manual/automática. No automático, a tripulação reserva cura e barreiras para quando são úteis; a prioridade de alvo pode ser alternada no painel e fica salva no dispositivo. Chefes preparando uma descarga têm prioridade enquanto a carga estiver ativa. Vanguardas usam Quebra casco ou uma técnica de ruptura disponível para interrompê-la. Eloa evita reaplicar Arrasto enquanto ele estiver ativo.
- Cada tentativa consome 3 pontos de Energia de um máximo de 20; 1 ponto retorna a cada 10 minutos, com estado salvo localmente. A tela de vitória mostra estrelas conforme os sobreviventes; a melhor nota fica salva por fase e cada estrela nova concede 3 Pérolas uma única vez. O relatório discrimina Conchas, XP, materiais, Pérolas, progresso do próximo marco de equipamento e a peça garantida na terceira fase; o jogador escolhe a próxima fase, repetir, trocar a equipe ou voltar ao Bastião.
- O Contrato da Jornada é diário e persistente: a primeira expedição vencida no dia concede +60 Conchas e +1 Selo além das recompensas normais; o Bastião marca o contrato como concluído até a próxima data local.
- O quadro da Jornada reúne a expedição diária, uma convocação e uma melhoria de navegante. As duas últimas tarefas concedem recursos resgatáveis; progresso e resgates ficam salvos e renovam na data local seguinte.
- No Bastião, o cartão da Jornada e os dados da Expedição tiveram texto e espaçamento reorganizados para caber melhor na janela de desenvolvimento 1280×720, sem sobrepor os botões.
- Quatro regiões percorrem o ciclo da campanha: Terraços da Vigília, Arquipélago das Agulhas, Coroa das Tormentas e Observatório Espiral. Cada uma tem identidade visual e dupla de inimigos próprios, com uma variante de chefe na terceira onda.
- Os quatro panoramas originais são mantidos para telas de hub/apresentação; o combate usa geometria de ambiente 3D sem plano panorâmico.
- Na câmera fixa de combate, 14 navegantes e os inimigos continuam como figuras 2.5D; Eshira é a primeira navegante integrada como modelo 3D rigado. A equipe ativa também aparece no Bastião, em escala maior e com balanço e respiração discretos.
- Executável Windows x64 de desenvolvimento recompilado com Sovel, a coleção rolável, o Ritmo da Corrente e os novos estados de combate; abre em janela redimensionável em `Builds/Windows/Development/NacarEcos.exe`. A versão padrão de lançamento segue em tela cheia.
- APK Android recompilado com os mesmos conteúdos em `Builds/Android/NacarEcos.apk`, identificado como `com.nacar.ecosdacorrente`; assinatura v1/v2 e identificador conferidos pelo script de build.
- A prévia de impacto para Windows fica em `Builds/Windows/CombatPolishPreview/NacarEcos.exe`; ela usa janela de desenvolvimento e contém barreiras orbitais persistentes, impactos com absorção, pulsos de suporte ampliados, figuras de combate maiores e animação sutil de repouso. O executável Windows e o APK Android acompanham essa versão.
- A prévia da economia de relíquias para Windows fica em `Builds/Windows/EconomyPreview/NacarEcos.exe`.
- Pagamentos reais, conta online, sincronização e serviços de produção ainda não fazem parte desta primeira etapa.

## Estado visual e Android

No Arsenal, a sugestão de melhoria considera os atributos finais após a troca e a ressonância. Vanguardas dão maior peso ao ataque, Guardiões à vida, e Tecelas e Vigias à velocidade. A confirmação mostra a prioridade usada e as diferenças de atributos.

A música de expedição varia por região. Um canal separado mistura vento e ressonâncias de cada ambiente com a trilha, com transição gradual entre regiões. O controle Música e Ambiência ajusta ambos os canais. Os loops são sintetizados por `Tools/GenerateNacarAudio.py`.

O combate usa geometria ambiental 3D, sem plano panorâmico 2D. Terraços da Vigília já tem fonte Blender, FBX, materiais Unity e prefab regional, mas sua primeira composição ainda precisa de revisão de câmera, escala e distribuição dos elementos antes de orientar os próximos cenários. A arquitetura compartilhada permanece como reserva para regiões sem prefab próprio. Os dados permitem marcar cada arena como fixa ou como percurso contínuo revelado a cada onda. Quatorze navegantes e a maioria dos inimigos ainda aparecem como ilustrações 2.5D; Nemi, Eshira e o Guardião de Sal são os primeiros modelos 3D esqueléticos experimentais. Modelagem, rig, animação, materiais e iluminação de produção ainda precisam ser feitos para boa parte do elenco e dos ambientes.

O fundo muda conforme a tela: o Bastião é um diorama 3D com panorama, enquanto a batalha acontece dentro do salão 3D; equipe, arsenal e códice usam uma imagem de ambiente 2D. A Convocação deixa o altar 3D visível e usa uma câmera dedicada. A mensagem de interface persistente fica fora da árvore de elementos recriada ao trocar de página. Os arquivos do press kit são imagens promocionais estáticas — não são os modelos jogáveis. A camada sonora usa arquivos WAV originais gerados para este projeto: ambiência contínua, cliques, ataques, impacto, cura, barreira, habilidade, revelação de pacote e vitória. O áudio ainda precisa de revisão em aparelhos reais. Multiplayer ainda não foi adicionado.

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

O mundo é um arquipélago fantástico suspenso entre nuvens. O jogo usa cenários de batalha separados e uma tela de bastião que funciona como hub de menus. A câmera atual do combate usa perspectiva, FOV 28° e uma posição 30% mais distante ao longo do mesmo eixo diagonal da variante anterior, mantendo cerca de 22° de inclinação. A comparação com uma batalha do RAID foi verificada na build Windows em janela. O blockout instancia o piso e a arquitetura no mesmo espaço 3D, com pedras irregulares; ainda pode ser lido como uma superfície de tabuleiro e não alcança o cenário contínuo integrado que usamos como referência. O cenário precisa de composição ambiental, modelagem, materiais e iluminação de produção.

A arte conceitual inicial usa nácar, tecido de vela, cordas e latão gasto. A arena de combate instancia geometria 3D, mas ainda não atingiu o resultado pretendido: a arquitetura é blockout e o piso de pedras facetadas ainda lê como superfície de tabuleiro. O enquadramento foi comparado em janela com uma batalha real do RAID; os personagens agora ocupam escala próxima, mas a composição e a câmera continuam em revisão. O objetivo visual é um cenário 3D contínuo e integrado, com profundidade e composição semelhantes à batalha de RAID; o panorama de campanha em imagem não é usado como fundo da câmera de combate. Nemi, Eshira e o Guardião de Sal agora têm modelos 3D rigados experimentais; o restante do elenco ainda usa principalmente figuras 2.5D.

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

## Cenários e campanha

A campanha tem quatro ambientes 3D originais, com sete fases por região. Terraços da Vigília, Ilhas das Agulhas e Tormentas usam percursos contínuos: entre ondas, a câmera e a tripulação avançam pelo cenário. Espiral mantém o combate na mesma área. Os recursos ficam em `Assets/Resources/Campaign/Arenas`; a configuração em `Assets/Resources/Campaign/regions.json` define o prefab, a distância e se a região avança. Os scripts de Blender em `Tools` permitem gerar novos ambientes.

O Atlas das Correntes permite selecionar fases desbloqueadas e repetir fases para melhorar a avaliação em estrelas. A vitória desbloqueia a próxima fase. Cada função também possui uma terceira ação tática com recarga própria, disponível no combate manual e automático.

## Brann em 3D

Brann possui modelo original criado em Blender, malha com esqueleto e animações Idle e Attack. O prefab é usado no combate e mantém a arte 2.5D como reserva. `Tools/GenerateBrannRigged.py` gera a fonte e o FBX. `Tools/PreviewBrann.py` renderiza as prévias em segundo plano. O modelo ainda tem acabamento estilizado de protótipo.

## Modelos de personagens pelo catálogo

Cada entrada em `Assets/Resources/Characters/roster.json` pode definir `riggedModelResource`, `skillAnimationTrigger` e `riggedModelScale`. O combate carrega o prefab e dispara o gatilho configurado. Sem prefab configurado, usa a arte 2.5D. A validação verifica o esqueleto e o gatilho no controller. Nemi, Eshira, Brann e Liora usam modelos 3D. A fonte de Liora é gerada por `Tools/GenerateLioraRigged.py`.

## Comparação de relíquias

No Arsenal, a confirmação de equipamento mostra a variação efetiva de ataque, vida e velocidade, incluindo a ressonância. Ao transferir uma peça, a confirmação informa o navegante que a perderá. As regras são verificadas em `NacarEquipmentChecks.RunFromCommandLine`.

Relíquias podem ser aprimoradas até +5 no Arsenal. Cada grau custa 40 vezes o número do próximo grau em Conchas e aumenta ataque e vida presentes na peça. Velocidade permanece constante. O save v5 conserva os graus e aceita itens de versões anteriores em +0. Peças legadas permanecem sem aprimoramento.

## Loja das Correntes

A loja permite trocar Pérolas por energia, Núcleos de Eco, Bruma e Selos. Os preços e limites diários são exibidos antes da confirmação. As compras e a data de renovação são salvas localmente. As chances de relíquias seguem as raridades do catálogo. A loja usa moeda obtida no jogo e ainda não integra pagamentos reais.

## Movimento no combate

Os avanços e recuos agora usam deslocamentos próprios sobre a posição de formação. Golpes incluem preparação, avanço e retorno, com reação ao impacto para alvos vivos. A atualização de movimento preserva a posição durante o avanço entre ondas. As ações táticas também participam das respostas à carga do chefe.

Os rigs com ossos de coluna e peito recebem uma inclinação procedural no impacto. Golpes fortes têm maior amplitude. A pose original é restaurada a cada quadro. O teste e as imagens de comparação são gerados por `NacarImpactChecks.RunFromCommandLine` e `NacarImpactChecks.RenderFromCommandLine`.

## Aprimoramento de técnicas

A ficha compara o efeito atual e o próximo grau antes de gastar Selos e Conchas. A prévia usa os multiplicadores de dano compartilhados com o combate. O grau da técnica aumenta o dano da habilidade e seus efeitos de cura ou barreira conforme o perfil. O golpe básico usa apenas o ataque do personagem.

## Navegação durante expedições

Sair para outro menu encerra a sessão de combate. Turnos e efeitos pendentes verificam a sessão antes de continuar. As configurações de áudio pausam a expedição e permitem voltar ao mesmo combate, inclusive durante a transição de ondas.

## Recuperação local do progresso

Ao salvar, o jogo mantém duas versões de uma cópia local do progresso com verificação de integridade. A leitura recupera a versão válida mais recente e mantém compatibilidade com os dados antigos. A carga limita níveis e recursos e corrige referências inválidas na equipe e nas relíquias. A cópia usa as preferências locais da plataforma e não oferece sincronização entre dispositivos.

Ao recuperar uma versão anterior, as chaves de progresso ausentes nela são removidas das preferências locais. Isso inclui estrelas e resultados de caçadas obtidos após aquela versão. As configurações de áudio permanecem intactas.

## Coleção em telas menores

A Tripulação e o Códice oferecem busca por nome, título, função, raridade, afinidade e facção. A busca ignora acentos e é aplicada ao confirmar a entrada. A ordenação alterna entre nome, raridade e nível. O teste em lote é `NacarCollectionChecks.RunFromCommandLine`.

A coleção ganhou filtro por função e preserva a posição da lista ao trocar de personagem. A ficha usa uma área rolável com trilhas de progressão em sequência e ações em duas linhas. A interface continua em paisagem com escala adaptativa.

## Condições das rotas

O Atlas permite selecionar uma fase desbloqueada e consultar suas condições antes de iniciar. As sete condições alteram a vida e o dano dos inimigos em todas as ondas, incluindo técnicas e chefes. O nome da condição aparece no combate.

## Cenários e percursos

Cada região em `Assets/Resources/Campaign/regions.json` referencia um prefab 3D, um céu panorâmico e um estilo de horizonte. O horizonte contém malhas no espaço do mundo e acompanha visualmente o deslocamento da câmera por paralaxe. O céu é uma textura panorâmica distante.

Terraços da Vigília, Agulhas e Tormentas avançam entre as três ondas. O Observatório Espiral mantém a posição. A distância entre encontros e o avanço são configurados por região. Para incluir outra região, crie o prefab e o céu em Resources, adicione o registro com uma chave única e escolha um estilo de horizonte existente. Um estilo inédito pode ser acrescentado em `NacarRegionalHorizon` e no validador. O Atlas acompanha a quantidade de regiões e permite rolagem.

Os céus regionais são gerados por `Tools/GenerateRegionalSkies.py`. As fontes editáveis das arenas ficam em `Assets/Art/Environments`.

## Tripulação inicial em 3D

Nemi, Orun e Tavi agora usam modelos com esqueleto no combate. Orun tem uma animação de guarda e Tavi uma de ataque. Liora também usa seu modelo rigado por meio do catálogo. As fontes de Orun e Tavi são geradas por `Tools/GenerateOrunRigged.py` e `Tools/GenerateTaviRigged.py`. As artes 2,5D permanecem disponíveis como reserva para os demais personagens.

Os modelos são estilizados e ainda precisam de refinamento artístico e de pesos de deformação. A validação do Editor confere os clips de animação e a presença de ossos e pesos.

## Música e efeitos sonoros

O Bastião, as expedições e a convocação têm músicas próprias com transição gradual. Vitória, derrota, avanço de onda, ruptura e alteração de Ritmo têm sinais sonoros separados. Os controles de volume continuam disponíveis em Som.

`Tools/GenerateNacarAudio.py` sintetiza as novas faixas em estéreo com NumPy. A validação do Editor verifica a presença, a duração mínima e a frequência dos recursos de áudio usados.

## Ondas de campanha

Cada região define três encontros em `regions.json`. Os registros especificam os arquétipos de cada posição, os multiplicadores de vida e o nome da onda. Guardiões regionais usam técnicas próprias, batedores têm maior iniciativa e chefes anunciam ataques em área. O Atlas mantém sete fases por região com condições de dificuldade.

O Editor valida as composições e pode renderizar as doze combinações com `NacarRegionalArenaPreview.RenderWaveProfilesFromCommandLine`.

## Transparência da convocação

As opções de convocação e relíquias exibem custo e saldo antes da confirmação. A tela de chances mostra a distribuição normal ou garantida e a chance individual conforme a coleção atual. A prioridade de inéditos pode reduzir a zero a chance de navegantes já descobertos naquela raridade.

As trocas usam moedas obtidas no jogo. Compras com dinheiro real permanecem desativadas.

## Veyra e Eloa em 3D

Veyra e Eloa usam modelos rigados próprios, com animações de repouso e de técnica. As fontes Blender e os FBX estão no projeto. O gerador é `Tools/GenerateVeyraEloaRigged.py`.

Os modelos são estilizados e usam pesos rígidos por peça. O acabamento de rostos, roupas e deformações ainda requer refinamento artístico.

## Verificação das regras de combate

As regras compartilhadas de afinidade, escala de vida e iniciativa ficam em `NacarCombatRules`. Execute **Nácar > Produção > Validar regras de combate** no Editor ou use `NacarCombatChecks.RunFromCommandLine` em lote. Os checks incluem todas as combinações de afinidade, desempates e uma simulação de 1.100 turnos.

## Cenários de combate

Os encontros regionais usam modelos 3D rigados. Rastreador de Sal, Condutor Tempestário e Sentinela do Observatório têm fontes Blender próprias em `Assets/Art/Enemies` e geradores em `Tools`. A validação de produção exige um prefab com rig e animação Attack para cada posição de inimigo. As prévias das três ondas de cada região podem ser geradas com `NacarRegionalArenaPreview.RenderTravelProofFromCommandLine`.

Os marcos de Vigília e Tormentas são prefabs 3D reutilizáveis em `Campaign/Scenery`. O campo `sceneryModules` posiciona cada peça por recurso, posição, rotação e escala. Os marcos podem ser substituídos por modelos artísticos novos sem alterar o combate. A transição de percurso usa uma curva suave de câmera com duração proporcional à distância. Os percursos atuais são curtos e cabem nos ambientes existentes. Uma rota mais longa exige ampliar a geometria e conferir a câmera em cada encontro.

Cada região referencia um prefab 3D em `Assets/Resources/Campaign/Arenas` pelo campo `arenaPrefabResource` de `Assets/Resources/Campaign/regions.json`. Os arquivos Blender editáveis e os FBX ficam em `Assets/Art/Environments`. A câmera enquadra a geometria em perspectiva. O céu distante pode usar um panorama esférico, enquanto o piso e os elementos próximos são geometria 3D.

Há dois modos de encontro. Com `arenaAdvancesBetweenWaves` ativado, a câmera e a tripulação percorrem a mesma cena entre ondas. `encounterOffsets` define as três posições ao longo do eixo Z em unidades Unity, começando em zero. Os intervalos podem ser diferentes. A geometria deve cobrir o enquadramento completo em todas as posições. Com a opção desativada, as três posições são zero e a câmera permanece na arena. Vigília, Agulhas e Tormentas usam percurso. Espiral usa arena fixa.

Para adicionar um cenário, modele a cena no Blender, exporte o FBX, configure materiais e escala no importador Unity, salve o prefab e registre a região no catálogo. O catálogo também define inimigos, ondas e céu. Valide os recursos e confira cada posição com a câmera de combate. O sistema atual desloca a formação com uma leve oscilação de passos. Animações de caminhada com ciclos de pernas próprios de cada personagem ainda precisam ser produzidas.

O jogo instancia a arena da região selecionada ao entrar na batalha e libera a anterior ao trocar de região. Um horizonte próprio pode ser registrado em `horizonPrefabResource` com o caminho do prefab em `Resources`, sem a extensão. O prefab deve usar as mesmas coordenadas da arena. Quando esse campo está vazio, `horizonStyle` pode selecionar um dos horizontes existentes ou ficar vazio se a arena já contém a distância. O céu continua sendo um recurso panorâmico. Para percursos novos, mantenha a origem do encontro em Z zero e confira o enquadramento nos três valores de `encounterOffsets`.

Durante o avanço, os navegantes 3D giram na direção do percurso e alternam as pernas pelos ossos `thigh`, `shin` e `foot`. A pose anterior é restaurada antes da avaliação do Animator. O teste em lote é `NacarTravelChecks.RunFromCommandLine`. O movimento ainda usa uma caminhada procedural compartilhada, sem ajuste de contato dos pés com o terreno.

O catálogo também aceita `encounterLateralOffsets` com três posições no eixo X e `travelBends` com duas amplitudes laterais, uma por transição. Os valores usam unidades Unity. A primeira posição lateral deve ser zero. A câmera e a formação seguem a mesma curva entre encontros. Para arenas fixas, todos os valores devem ser zero. Os valores são opcionais e assumem zero quando ausentes. A geometria precisa cobrir também os desvios laterais.

Os Terraços da Vigília agora usam uma passagem alongada de pedra, com bordas de basalto, pórticos e balizas laterais. A geometria do horizonte pertence ao próprio prefab. O cenário continua em acabamento artístico e precisa de materiais e detalhes mais refinados para atingir a referência visual desejada.

Os pórticos dos Terraços possuem blocos de pedra separados, bases moldadas e detalhes de esmalte e pérola. A fonte editável e o gerador Blender incluem essa construção.

Para distribuir peças ao longo de um percurso, cada entrada de `sceneryModules` aceita `repeatCount` e `repeatOffset`. A primeira posição continua definida por `position` e as demais são obtidas somando o deslocamento a cada cópia. O deslocamento usa coordenadas locais da arena. O limite atual é de 32 cópias por entrada. Agulhas usa essa opção para distribuir cristais pelo percurso. Os modelos 3D e a geometria do piso permanecem independentes dessas peças.

As recompensas de campanha concedem pérolas apenas pelas estrelas novas de cada fase. A vitória avança o desbloqueio, concede 55 XP por navegante até o limite do Rumo e pode conceder uma relíquia a cada três fases. `NacarCampaignRewardChecks.RunFromCommandLine` verifica progressão, repetição e limites de XP.

A iluminação de combate usa luz solar e névoa de distância configuradas por região. Ao voltar ao Bastião ou abrir a convocação, a iluminação padrão é restaurada. `NacarRegionalLightingChecks.RunFromCommandLine` verifica a alternância e os parâmetros regionais.

## Códice e Kallun

Veyra e Eloa possuem faces esculpidas e piscadas em repouso e na técnica. `NacarBlinkChecks.ImportVeyraEloaAndCheckFromCommandLine` reconstrói os prefabs e verifica as curvas oculares no Unity.

Orun possui face esculpida e piscadas nos clips Idle e Guard. `NacarBlinkChecks.ImportOrunAndCheckFromCommandLine` reconstrói o prefab e verifica as curvas oculares.

Tavi possui face esculpida e pálpebras ligadas aos ossos oculares. As animações Idle e Attack incluem piscadas. O gerador está em `Tools/GenerateTaviRigged.py` e `NacarBlinkChecks.RunFromCommandLine` verifica as curvas importadas.

Nemi recebeu uma malha facial com perfil de mandíbula e maçãs do rosto, pálpebras, nariz e lábios modelados. O gerador compartilhado oferece `sculpted_head` para novos modelos. A validação do rig e da animação Cast permanece no pipeline de Nemi. Para regenerar sem renderizar o retrato no Blender, defina `NACAR_SKIP_PORTRAIT=1`.

Eshira também usa a malha facial com mandíbula e maçãs do rosto, pálpebras, nariz e lábios modelados. O pipeline valida o rig e a deformação Cast no Unity.

Eshira e Nemi possuem ossos oculares animados para piscar em Idle e Cast. `NacarBlinkChecks.RunFromCommandLine` verifica as curvas importadas dos dois olhos. `ImportAndCheckFromCommandLine` também reconstrói os prefabs e controladores.

Os botões de combate exibem o dano previsto contra o alvo selecionado e o tempo de recarga da técnica. Técnicas de suporte exibem cura ou barreira. O cálculo de cada impacto considera afinidade, ruptura e marca e é compartilhado com a resolução do golpe. Técnicas de múltiplos impactos identificam o valor inicial ou por alvo. O teste `NacarCombatChecks.RunFromCommandLine` verifica as regras de dano.

Técnicas de dois impactos procuram um segundo inimigo vivo após o primeiro golpe. Quando resta apenas o alvo original, o segundo impacto ocorre se ele sobreviver. A previsão mostra os impactos possíveis e considera a marca consumida.

Em telas com proporção útil inferior a 1,6, o combate reorganiza a tripulação e as ações em faixas horizontais. A prévia de layout pode ser renderizada com `NacarBattleHudPreview.RenderCompactFromCommandLine`. A validação de áreas seguras inclui as proporções compactas.

O Códice exibe o elenco em uma grade rolável, com filtros por função e estado de recrutamento. Cada ficha mostra título, afinidade, facção, biografia e técnica, com acesso à tripulação ou convocação. Os filtros reiniciam a rolagem.

Kallun possui uma primeira malha 3D com esqueleto, animações Idle e Cast e farol próprio. A fonte editável está em `Assets/Art/Characters/Kallun` e o gerador em `Tools/GenerateKallunRigged.py`. O modelo ainda é uma primeira passagem estilizada e precisa de acabamento artístico para atingir a qualidade visual final. Para renderizar a interface em lote, use `NacarCodexPreview.RenderFromCommandLine` no Unity.

Os controles de navegação e ação usam uma moldura de latão e detalhes de vidro-marinho gerada por `Tools/GenerateNacarControlTrim.py`. A moldura se adapta às dimensões do botão e preserva as cores de estado. Os cartões com conteúdo próprio mantêm sua composição.

Saelu possui modelo 3D com esqueleto, arco, aljava e animações Idle e Attack. A fonte Blender está em `Assets/Art/Characters/Saelu` e o gerador em `Tools/GenerateSaeluRigged.py`. A prévia pode ser renderizada com `NacarRegionalArenaPreview.RenderSaeluFromCommandLine`.

Maela possui modelo 3D com esqueleto, lança de lâmina dupla e animações Idle e Attack. A fonte está em `Assets/Art/Characters/Maela` e o gerador em `Tools/GenerateMaelaRigged.py`. A prévia pode ser renderizada com `NacarRegionalArenaPreview.RenderMaelaFromCommandLine`.

Yori possui modelo 3D com esqueleto, três sinos e animações Idle e Cast. A fonte está em `Assets/Art/Characters/Yori` e o gerador em `Tools/GenerateYoriRigged.py`. A prévia pode ser renderizada com `NacarRegionalArenaPreview.RenderYoriFromCommandLine`.

## Cenário do Observatório

O Observatório Espiral tem marcações de piso em geometria 3D e marcos orbitais reutilizáveis nas margens. O prefab `Campaign/Scenery/MarcoOrbital` pode ser distribuído pelo catálogo de regiões. Para reconstruí-lo, execute `NacarOrbitalBeaconSetup.BuildFromCommandLine` no Unity. O teste de percurso verifica suas três malhas e a ausência de colisores.

## Progressão dos navegantes

Os Rumos preservam o crescimento dos níveis já concluídos. A promoção reinicia o nível exibido e acrescenta os bônus do novo Rumo. A tela de confirmação mostra o ganho de atributos-base e o custo. `NacarHeroProgressionChecks.RunFromCommandLine` verifica os níveis, as promoções e a ascensão.

## Efeitos de suporte

Chefes que preparam uma descarga podem ser interrompidos por Quebra Casco ou por uma técnica de ruptura. A interrupção remove a carga, limpa o indicador visual e zera o Ritmo do chefe. A previsão de intenção informa essa possibilidade durante a carga.

Os batedores inimigos usam Investida Rápida a partir da segunda onda. A técnica absorve dano pelas barreiras e reduz 18 pontos de Ritmo do alvo. A recarga acompanha as rodadas de combate.

A cura individual prioriza o aliado vivo com menor proporção de vida. Empates favorecem a maior quantidade de vida ausente. A IA usa o perfil da técnica para decidir quando curar ou aplicar Arrasto, permitindo compartilhar o comportamento entre navegantes.

A cura exibe o valor efetivamente recuperado em verde e uma espiral de pérolas no aliado. A proteção persistente apresenta seis pérolas orbitais. Os efeitos acompanham os pontos de vida e de barreira existentes. A validação de compilação cobre Windows e Android; a aparência dos efeitos durante uma partida ainda requer inspeção visual.

A prévia dos efeitos de suporte pode ser gerada em lote com `NacarRegionalArenaPreview.RenderSupportFromCommandLine`. A espiral de cura usa dois fios luminosos e pérolas animadas. A prévia estática usa a mesma função de posicionamento das pérolas empregada em execução.

## Regras de convocação

O painel de chances inclui o lote de dez. A probabilidade individual de descoberta considera a garantia e o esgotamento dos inéditos de cada raridade durante o lote. Os testes de convocação cobrem essas situações.

As tarefas, a loja e o contrato diário usam a maior data local observada e salva. Retroceder o relógio não reabre os limites já registrados. A recarga de energia preserva a referência anterior durante retrocessos. O funcionamento offline não oferece proteção contra alteração do save ou avanço manual da data. `NacarDailyClockChecks.RunFromCommandLine` verifica as transições e os limites de energia.

A tela de chances abre na garantia quando a próxima chamada de Conchas é a décima. As probabilidades individuais usam o mesmo cálculo de prioridade para navegantes inéditos empregado na exibição. Execute `NacarSummonChecks.RunFromCommandLine` em lote para verificar os intervalos de garantia e os cálculos de chances. A troca por Pérolas mantém seu contador independente.

A confirmação informa a posição da garantia no lote de dez e oferece acesso às chances. O teste cobre posições e quantidades de garantia em lotes de até 25 chamadas.

## Variações de cenário

Cada região pode usar um prefab 3D próprio. O campo `arenaAdvancesBetweenWaves` controla se a câmera e a tripulação avançam pelo percurso. Os deslocamentos longitudinais, laterais e as curvas ficam no catálogo de regiões.

As peças de `sceneryModules` aceitam `variationSeed`, `yawVariation` em graus e `scaleVariation` como fração da escala. A mesma semente e o mesmo índice produzem a mesma variação em cada execução. Os valores padrão preservam a transformação original. Use `NacarTravelChecks.RunFromCommandLine` para verificar as regras de percurso e distribuição.

O Arsenal sugere conjuntos de Lente, Casco e Selo considerando os atributos,
a função do navegante e a ressonância por raridade. A comparação permite confirmar
a troca e preserva as peças equipadas em outros navegantes.

## Graus das técnicas

No grau 5, a técnica reduz sua recarga em um turno do próprio navegante,
com mínimo de um turno. A ficha e a confirmação de aprimoramento mostram a
recarga resultante. A regra também se aplica a resgate e técnicas de suporte.
