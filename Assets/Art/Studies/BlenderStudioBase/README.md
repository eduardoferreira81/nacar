# Base humana Blender Studio

Base anatômica feminina realista extraída do Human Base Meshes v1.4.1, distribuído sob CC0.

Fonte https://www.blender.org/download/demo-files/
Arquivo https://mirror.blender.org/demo/asset-bundles/human-base-meshes/human-base-meshes-bundle-v1.4.1.zip

SHA-256 do ZIP 811F43ACCBB31A88266D932F8F5563B2D13586FCA0BA2693AAD1F5FE582B3515

Tools/ExtractBlenderStudioBase.py extrai a malha base e os olhos do arquivo human_base_meshes_bundle.blend. Execute com Blender em segundo plano, passando o caminho do arquivo após --.

O arquivo é uma base de estudo. Ainda requer identidade facial, cabelo, figurino, rig, animações e revisão de desempenho para uso no jogo.

BuildNacarStudioRig.py cria um esqueleto de estudo com pesos automáticos. A revisão de poses e a integração ao jogo continuam pendentes.

Os pontos do esqueleto foram ajustados à anatomia da base. pose-study.png mostra uma pose de teste. Os pesos e as roupas ainda precisam de revisão artística.

O estudo separado do astrolábio inclui haste, anéis e pérola. BuildNemiAstrolabeStudy.py reconstrói o objeto editável. Ainda falta ajustar a empunhadura à mão e integrar ao personagem.

ExportNacarStudioStudy.py gera um FBX de estudo com Idle e Cast. A reimportação no Blender confirmou malhas, esqueleto e ações. O FBX ainda não contém o figurino final nem foi validado na Unity.
