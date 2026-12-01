# Separação de misturas

**Química · Exploração individual offline · 12–18 min.** Os dois verbos são **separar** e **comparar**. O aluno prevê onde ficará um componente, monta o equipamento e compara sua hipótese com o que recuperou. A composição química de cada componente é preservada.

## Percurso e modelo científico

| Amostra inicial | Intervenção do aluno | Evidência no equipamento |
|---|---|---|
| 100 g de água + 10 g de areia | Encaixar o filtro de papel ou o decantador. Abrir a alavanca. Repetir para comparar técnicas. | Filtração idealizada recolhe 100 g de água e retém 10 g de areia. Na decantação a areia sedimenta primeiro. Transferem-se 80 g de água e ficam 20 g com os 10 g de areia. |
| 100 g de água + 5 g de sal dissolvido | Filtrar e examinar o filtrado, ou destilar diretamente. | O sal dissolvido atravessa o papel. A destilação parcial recupera 75 g de água. O balão mantém 25 g de água com 5 g de sal. |
| 100 g de água + 5 g de sal + 10 g de areia | Prever onde ficará a areia. Filtrar, guardar o resíduo, trocar o filtro pelo condensador e prever onde ficará o sal. | Os 10 g de areia ficam retidos no primeiro estágio. O filtrado salino alimenta o segundo. O saldo final discrimina areia retida, solução residual e destilado. |
| Tinta com dois pigmentos | Encaixar o papel. Aplicar a gota na origem, escolher o solvente A ou B, prever a separação e liberar o processo. | Frente a 8 cm. Azul e amarelo percorrem respectivamente 2 e 6 cm com A, 4,4 e 2,8 cm com B. São afinidades cadastradas; os valores pertencem aos sistemas papel/solvente desta simulação. |

Modelamos transferências ideais a velocidade didática. A cor da água é um contraste para leitura do nível. A cromatografia compara distâncias desde a origem, medidas na mesma tira. O ponto de aplicação fica acima do reservatório de solvente. As massas vêm do modelo, independentemente dos efeitos gráficos. [Referência didática da Royal Society of Chemistry](https://edu.rsc.org/resources/11-14-years/elements-compounds-and-mixtures/separating-mixtures)

## Bancada e operação XR

O aluno encontra os quatro frascos identificados por composição e os instrumentos em um expositor frontal. Escolhe a amostra pelo frasco, segura o instrumento pela peça, leva-o ao encaixe central e solta. O nome e o estado aparecem na bancada. Um instrumento inadequado pode encaixar mecanicamente; ao tentar iniciar, a leitura local explica o próximo gesto. O filtro e o condensador podem ser trocados entre etapas pelo mesmo encaixe. Objetos soltos fora da área retornam ao suporte.

Registra uma das duas hipóteses perto do equipamento. A alavanca abre o processo; fechá-la pausa níveis, recuperação e migração. Para comparar resultados, o aluno lê a ficha junto aos recipientes, ativa o corte de partículas quando quiser e pode repetir com outra técnica ou solvente. A sala reutiliza o rig XR e o padrão de silhueta apenas sobre a peça em foco. A preferência de movimento reduzido preserva as mudanças de quantidade e suprime a animação decorativa do escoamento.

## Inventário de interfaces e objetos acionáveis

| Elemento | Local e ação | Visibilidade e simultaneidade |
|---|---|---|
| Frascos de amostra e rótulos fixos | Lado esquerdo. Selecionar por contato ou raio. O rótulo informa os componentes. | Quatro presentes desde a entrada. Trocar após registrar uma previsão ou iniciar solicita confirmação. |
| Quatro módulos e suporte de engate | Expositor ao alcance e encaixe central. Segurar, soltar, remover e trocar a peça; nome abaixo de cada posição. | Sempre disponíveis; a peça em uso permanece presa enquanto há transferência em curso ou pausada. |
| Alavanca e identificação | À direita do engate. Abrir/continuar ou fechar/pausar. No condensador indica aquecimento e no papel indica desenvolvimento. | Sempre visível. Acionamento prematuro devolve instrução local e restaura o estado da alavanca. |
| Ficha fixa da bancada | Nome da amostra, etapa, hipótese de duas alternativas, instrução e balanço de quantidades. Consultar e comparar. | Uma por sala. Resultados se atualizam com o processo; a previsão fica bloqueada depois de iniciar. |
| Aplicar gota e trocar solvente | Duas ações contextuais na ficha do ensaio de tinta. | Visíveis somente para tinta; preparação bloqueada após o início. |
| Corte de partículas | Comando “Exibir partículas” na ficha. Exibe representação esquemática e legenda perto da leitura de resultados. | Fechado na entrada. Símbolos didáticos de partículas e bandas dependem da técnica em uso. |
| Reiniciar mistura / Voltar ao Hub | Faixa inferior da bancada. Restaura a amostra ou deixa a sala. | Disponíveis em exploração. A confirmação substitui as ações de operação e mantém o estado ao cancelar. |
| Confirmação contextual | Na mesma bancada. Cancelar ou confirmar reinício, saída ou troca com progresso. | Aparece apenas sob pedido. A simulação congela durante a decisão. |

## Mockups e protótipo

As imagens abaixo são **propostas capturadas do HTML**. Os botões de amostra e instrumento no navegador simulam selecionar um frasco e encaixar um módulo com os controles XR. [Abrir protótipo offline](prototypes/separacao-de-misturas/index.html)

| Chegada e primeiras ações | Manipulação e erro recuperável |
|---|---|
| ![Bancada antes da montagem](../GeneratedMedia/GDD/separacao-de-misturas/bancada.png) | ![Abrir a alavanca sem encaixar o instrumento](../GeneratedMedia/GDD/separacao-de-misturas/encaixe.png) |
| ![Primeiro estágio com a transferência pausada](../GeneratedMedia/GDD/separacao-de-misturas/filtracao.png) | ![Comparação ao fim da destilação com retenção da areia do primeiro estágio](../GeneratedMedia/GDD/separacao-de-misturas/comparar.png) |
| ![Consulta às bandas na tira de papel](../GeneratedMedia/GDD/separacao-de-misturas/cromatografia.png) | ![Confirmação de reinício junto à bancada](../GeneratedMedia/GDD/separacao-de-misturas/confirmar.png) |

Os PNGs são locais, em pasta de mídia ignorada. Para reproduzir depois de clonar, execute `node docs/prototypes/separacao-de-misturas/check.cjs` com as dependências locais de `Tools/tecaverso-demo`.

## Critérios de aceite

1. Registrar uma hipótese incorreta, obter um resultado válido e comparar as duas informações sem que o erro da hipótese bloqueie o experimento.
2. Usar areia com os dois métodos, observar a sedimentação antes de verter, recuperar o resíduo e explicar a diferença entre eles.
3. Conservar cada componente na passagem do filtro para o balão e ao pausar. O sal fica dissolvido no filtrado ou no líquido do balão.
4. Testar ausência de equipamento, método incompatível e papel sem gota. Corrigir no próprio instrumento. Reiniciar e trocar amostras sem carregar resíduos de outra tentativa.
5. Comparar os dois solventes na cromatografia a partir da mesma linha de origem. Cancelar saída/reinício durante transferência e preservar o estado.
6. Caminhar, selecionar com raio ou mão, operar o engate, a alavanca e a ficha. Verificar textos na entrada e a curta distância, o contorno da peça e o corte nos dois estados de movimento.