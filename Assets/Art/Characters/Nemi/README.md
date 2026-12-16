# Protótipo de batalha da Nemi

`Proof/nemi-concept-v02.png` apresenta a direção visual original para a próxima escultura. A folha inclui vistas de frente e costas e detalha a trança, o manto, o casaco e a madrepérola. O conceito ainda precisa ser convertido em malha 3D e validado no jogo.

A batalha de validação repete um único modelo 3D nos dois lados. A geometria de referência é Female Knight Rigged, disponibilizada por Grab3D sob CC0 1.0. O modelo não é exclusivo do Nácar e seu figurino ainda difere da arte da cartógrafa. É uma referência provisória de acabamento e integração.

Fonte https://grab3d.com/models/characters/female-knight/
Arquivo https://grab3d.com/dl/female-knight-rigged/female-knight-rigged.glb
Licença https://grab3d.com/license/

O arquivo original está em Source/knight-cc0.glb. PrepareNemiFinalTextures.py extrai e recolore os mapas PBR. BuildNemiPrototype.py exporta o rig e os clipes no Blender. NemiPrototypeSetup.Build configura a importação na Unity.

A versão final exige rosto e figurino próprios, astrolábio ajustado à mão, revisão de animações e otimização para Android. A repetição dos atores é temporária e serve à validação visual da batalha.

Proof/battle-prototype.png registra a batalha renderizada na Unity com o modelo repetido. A malha importada tem cerca de 236 mil vértices e precisa de redução para Android. O cenário permanece em revisão visual.

A malha de teste passou por redução para 112 mil vértices antes da exportação. O astrolábio é anexado à mão em tempo de execução. O enquadramento de batalha foi aproximado para revisão visual. A qualidade final e o desempenho em Android ainda precisam de validação.

Para gerar a versão móvel, execute BuildNemiPrototype.py no Blender com a variável de ambiente NACAR_NEMI_MOBILE=1. A malha base usa redução de 16% e mantém os acessórios e o esqueleto. Execute NemiPrototypeSetup.Build na Unity para criar os prefabs desktop e móvel. O jogo seleciona o prefab móvel em Android. A versão desktop usa redução de 35%.
