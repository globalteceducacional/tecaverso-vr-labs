# Química no Tecaverso

O catálogo reúne seis salas individuais offline. No início desta revisão, o Hub já abria Modelos atômicos, Reações químicas e Tabela periódica. Eletroquímica tinha um GDD e um protótipo navegável. Soluções e pH passaram a compartilhar uma sala com duas bancadas independentes. Em uma, o aluno prepara e dilui soluções de sais. Na outra, mede uma neutralização em uma amostra própria, preservando o que preparou. Separação de misturas ocupa a sexta sala.

| Sala | Dois verbos | O que o aluno observa |
|---|---|---|
| [Modelos atômicos](gdd-quimica-estrutura-da-materia.md) | Montar e identificar | Ajusta prótons, nêutrons e elétrons e lê elemento, isótopo e carga. |
| [Reações químicas](gdd-quimica-reacoes.md) | Combinar e observar | Coloca dois reagentes nos suportes e procura evidências de transformação. |
| [Soluções e pH](gdd-quimica-solucoes.md) | Preparar e medir | Prepara e dilui uma solução. Na estação de [pH](gdd-quimica-acidos-bases-ph.md), dosa, mede e compara com o indicador. |
| [Tabela periódica](gdd-quimica-tabela-e-ligacoes.md) | Selecionar e consultar | Explora cubos de 118 elementos, suas propriedades, ocorrência e usos. |
| [Eletroquímica · pilhas](gdd-quimica-eletroquimica.md) | Montar e medir | Monta uma pilha, mede a tensão e observa o que muda ao abrir o circuito, trocar metais ou inverter as pontas do voltímetro. |
| [Separação de misturas](gdd-quimica-separacao-de-misturas.md) | Separar e comparar | Escolhe o aparato de acordo com a mistura e compara o material inicial com as frações obtidas. |

Na sala de Eletroquímica o aluno monta uma célula galvânica. Essa é a unidade que pode ser associada a outras em uma bateria. O foco da atividade é descobrir de onde vem a tensão medida entre os terminais, inclusive antes de acender a lâmpada.

## Plano de execução e implementação

| Etapa | Entrega | Como conferir |
|---|---|---|
| 1. Inventariar | Conferir cenas habilitadas, catálogo e modelos. Preservar as três salas já existentes. | O ponto de partida tem três cenas de Química acessíveis e três vagas. |
| 2. Projetar a atividade | Rever os GDDs das três vagas, os gestos físicos e os casos que o modelo aceita ou recusa. | Cada leitura tem unidade ou escala e cada impedimento indica como continuar. |
| 3. Prototipar | Implementar o fluxo em HTML local, incorporar imagens de entrada, manipulação, leitura, erro e confirmação nos GDDs. | Percorrer os estados pelo navegador antes da autoria da interface Unity. |
| 4. Implementar | Salvar uma cena por sala com o rig XR e a identidade do projeto. Ligar instrumentos, restrições e efeitos ao mesmo modelo. | Um gesto muda o estado uma vez. Medição, fluxo e efeito respondem à mesma montagem. |
| 5. Revisar no Editor | Exercitar um percurso válido e um inválido, remover peças, cancelar e reiniciar. Examinar capturas a partir da altura do aluno e em detalhe. | Corrigir o problema encontrado e repetir o gesto ou o enquadramento. |
| 6. Integrar e contar | Habilitar as três cenas novas e abrir cada uma pelo Hub. | Seis salas por disciplina, 24 cenas de laboratório no catálogo. Registrar à parte o que ainda precisa de headset. |

## Contratos compartilhados propostos

- **Modelo antes do efeito:** cada sala mantém cálculos e estado em C# independentes de Shader Graph, partículas, TMP e GameObjects quando possível. A apresentação recebe estado calculado; VFX não decide volume, concentração, pH, produto, energia ou probabilidade.
- **Transferência de material:** um recipiente possui capacidade, conteúdo e quantidade. Origem, destino, vazão e derramamento têm estados explícitos. Inclinação e proximidade iniciam a transferência; o fluxo visual acompanha o volume realmente transferido. Pausar não duplica nem perde conteúdo.
- **Kit visual de líquidos:** nível, superfície horizontal e oscilação por Shader Graph; jato e gotas, com efeitos específicos conforme a sala. Reações já usa o shader e duas malhas da [amostra Unity](https://assetstore.unity.com/packages/essentials/tutorial-projects/shader-graph-examples-vfx-sample-project-372864), isolados em ThirdParty/UnityLiquidSample, com adaptação em Shared/Liquids. Cenas e configurações do exemplo foram retiradas. URP verificado no Editor; custo e estéreo em headset pendentes. Espuma e vapor de outros GDDs não estão implementados por consequência dessa integração.
- **Linguagem molecular:** símbolos e cores consistentes entre salas; partículas ampliadas e contagens gráficas sempre identificadas como modelos didáticos. A vista macroscópica e a microscópica consultam o mesmo estado, mas não precisam ter escala ou tempo físicos idênticos.
- **Interação e UI:** XR Grab Interactables, sockets, controles 3D oficiais da Unity quando adequados, uGUI/TMP e retorno ao Hub compartilhados. Cada controle segue a tarefa: escolha nomeada para casos, botões −/+ para inteiros, toggles para visualizações e medidores para resultados. Sem painel genérico repetido nas seis salas. Seguir [UI Guidelines](../UI_GUIDELINES.md) e [Design System](../DESIGN_SYSTEM.md); Química usa roxo como acento de disciplina, sem pintar todo o ambiente de roxo.
- **Estado e autoridade:** primeira entrega individual. Ao considerar LAN, o anfitrião comandará manipulações que mudam o modelo; visualizações locais poderão ser preferências por participante. Não afirmar sincronização coletiva antes de implementá-la.
- **Performance:** priorizar poucos efeitos simultâneos, pooling, materiais reutilizados, textos atualizados por eventos e leitura em headset. Efeitos não devem esconder resultados, induzir enjoo ou alterar a câmera.

## Limites comuns e validação

Catálogos de elementos, substâncias e misturas são finitos e declarados. Uma combinação não cadastrada não autoriza inventar resultado químico; a mensagem deve indicar o limite do laboratório sem afirmar impossibilidade universal. Unidades, hipóteses e valores educacionais de cada caso precisam ser revisados antes de implementar.

Critérios transversais de aceite: a quantidade exibida coincide com a quantidade calculada; transições de pausa/reinício são determinísticas; interações funcionam por pega ou raio XR conforme o objeto; conteúdo científico permanece legível sem depender apenas de cor; o resultado visual corresponde ao caso selecionado; o frame rate e a leitura são avaliados no headset. Documentação é planejamento, não evidência de execução. Nenhum build sem autorização explícita.

## Protótipos offline

- [Eletroquímica · pilhas](prototypes/eletroquimica/index.html)
- [Soluções e pH](prototypes/solucoes-ph/index.html)
- [Separação de misturas](prototypes/separacao-de-misturas/index.html)

## Verificação no Unity

Em 25/11/2026, o percurso de Play abriu as seis salas por seus cartões em **Explorar sozinho → Química**, exercitou uma atividade em cada sala e voltou ao Hub por seu controle de saída. O catálogo e as cenas habilitadas apontam para seis caminhos distintos por disciplina.

| Bancada | Comportamento verificado |
|---|---|
| Modelos atômicos e Tabela periódica | Montar hidrogênio, alternar para a nuvem e consultar o urânio entre os 118 elementos. |
| Reações químicas | Selecionar HCl e NaOH nos suportes A/B e consultar a ficha do par. |
| Soluções e pH | Dosar água e KCl, recusar uma ferramenta sobre a estação errada, cancelar o esvaziamento e bloquear doses durante a pausa. Com a sonda imersa, quatro doses de 5 mL na bureta produziram a leitura de pH 7,00, o indicador verde e cinco pontos na curva. O modelo verificou também saturação, diluição e excesso de titulante. |
| Eletroquímica | Encaixar e remover peças por eventos XR, recusar o cartucho incompatível, abrir a carga, inverter a leitura, consultar as semirreações e cancelar o reinício. O modelo percorreu 72 configurações dos metais, cabos, polaridade e carga. |
| Separação de misturas | Recusar o acionamento vazio, prever o resultado, filtrar areia, destilar o filtrado, pausar, cancelar uma troca e comparar o percurso dos pigmentos no papel. |

Para repetir, abra a cena Hub em Play e use **Tecaverso → Química → Verificar seis percursos pelo Hub em Play**. O resultado fica em `Library/QA/chemistry-hub.txt`. As vistas de revisão das bancadas ficam em `GeneratedMedia/ChemistryReview/`. A avaliação de alcance com as duas mãos, leitura estereoscópica e desempenho no dispositivo exige uma sessão em headset.

As revisões visuais alinharam as placas com os instrumentos, desobstruíram a ficha de Separação, reposicionaram o voltímetro acima da ponte salina e tornaram a escala do gráfico de pH legível com a sonda imersa. Após retirar um identificador de tutorial obsoleto do Hub, o percurso final passou pelas seis salas com monitoramento de erros e exceções.



