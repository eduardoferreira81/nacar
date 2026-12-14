# Estudo de malha 3D — Nemi

Estudo de personagem gerado a partir da arte original de Nemi. Este OBJ não está ligado às cenas nem incluído nas builds do jogo.

## Arquivos

- `source-reference.png` — referência frontal limpa para a reconstrução.
- `nemi-turnaround-model-reference-v01.png` — folha nova com vistas frontal, três quartos, lateral e traseira, além do astrolábio isolado. Serve para orientar uma futura malha limpa e rigável; não é asset de gameplay.
- `mesh.obj`, `mesh.mtl`, `texture.png` — malha estática e textura UV geradas.
- `preview-unity-front.png`, `preview-unity-side.png` — capturas da malha importada no Unity, com iluminação simples.

## Resultado

- 74.578 vértices e 92.524 triângulos em resolução de extração 256.
- Textura UV de 1024 px; OBJ com aproximadamente 11,6 MB.
- O TripoSR produz coordenadas com Z para cima. A prévia Unity rotaciona o modelo para Y para cima.
- A superfície e a textura mantêm a silhueta, o manto e o cajado reconhecíveis, mas a face, as mãos, as bordas do manto e os volumes ainda têm ondulações visíveis.
- Não tem esqueleto, pesos, animações ou topologia otimizada para deformação. É referência de modelagem, não um asset de produção.

## Referência de modelagem

![Folha original de vistas para modelagem de Nemi](nemi-turnaround-model-reference-v01.png)

## Capturas Unity

![Vista frontal da malha de Nemi](preview-unity-front.png)

![Vista lateral da malha de Nemi](preview-unity-side.png)

## Pipeline usada

1. Criar uma referência frontal de corpo inteiro a partir da arte de Nemi.
2. Gerar a forma com [TripoSR](https://github.com/VAST-AI-Research/TripoSR), usando inferência CUDA na GTX 1060 Max-Q de 6 GB.
3. Extrair a superfície com `torchmcubes` compilado em CPU e preparar a textura UV de 1024 px.
4. Importar o OBJ no Unity, corrigir a orientação Z-up para Y-up e revisar frente e lado.

Na execução medida: inferência 6,7 s; extração 33,5 s; bake de textura 50,5 s; exportação 6,8 s, sem contar a inicialização do modelo.

## Licenças das ferramentas

O cartão oficial do TripoSR lista MIT para código e pesos. `torchmcubes` é MPL-2.0 e foi usado apenas na geração; nenhum dos seus binários foi incluído no jogo. O arquivo gerado aqui é conteúdo original do projeto Nácar.
