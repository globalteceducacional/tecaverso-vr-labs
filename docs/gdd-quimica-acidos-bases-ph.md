# Short GDD — Ácidos, bases e pH

**Bancada de medição da sala Soluções e pH.** O [GDD da sala](gdd-quimica-solucoes.md) contém seu inventário completo de interfaces, rótulos e objetos XR, além dos cinco estados do [protótipo interativo](prototypes/solucoes-ph/index.html). Teste as duas bancadas em qualquer ordem. A bancada de sais conserva a preparação enquanto o aluno mede a neutralização.

![Posição da amostra, dosagem, consulta do indicador e histórico de pH](../GeneratedMedia/GDD/solucoes-ph/leitura.png)
![Confirmação de reinício da amostra](../GeneratedMedia/GDD/solucoes-ph/confirmacao.png)

O experimento inicia com 20 mL de HCl a 0,010 mol/L. A pipeta fornece 1 mL de NaOH por acionamento e a bureta fornece até 5 mL, ambos a 0,010 mol/L. Trocar a amostra permite realizar a titulação inversa. A capacidade do recipiente é de 60 mL. A 25 °C considera-se dissociação completa, volumes aditivos e produto iônico da água de 10⁻¹⁴. A equivalência ocorre aos 20 mL dosados, com pH 7. A meta didática é pH entre 6 e 8. O gráfico registra leituras apenas quando a sonda toca o líquido, incluindo quando é mergulhada após uma dose. A pausa impede novas doses. A mistura assume a cor do indicador selecionado. Azul de bromotimol muda entre 6,0 e 7,6; alaranjado de metila entre 3,1 e 4,4. [Royal Society of Chemistry, cores e faixas dos indicadores](https://edu.rsc.org/download?ac=14875)

## Objetivo e pergunta

Como a adição gradual de uma solução ácida ou básica altera o pH? O aluno mede, prevê uma faixa, dosa e relaciona o valor numérico à resposta de um indicador. Esta sala investiga **medição e neutralização gradual**, enquanto [Reações químicas](gdd-quimica-reacoes.md) compara diferentes tipos de transformação.

## Sala e objetos

- Um recipiente transparente graduado, pipeta e bureta de doses calibradas e sonda de pH agarrável com suporte de imersão. O leitor troca o indicador. O modelo considera mistura homogênea após cada adição.
- Um gráfico vertical próximo ao recipiente registra pH medido versus volume adicionado. O leitor fixo mostra a medição da sonda e a faixa de transição do indicador escolhido. A consulta **Íons** identifica se há excesso de H₃O⁺ ou OH⁻.
- O líquido usa nível e oscilação por Shader Graph; gotas e fluxo são efeitos visuais. A cor do indicador é derivada do pH calculado e de sua faixa cadastrada, não da quantidade de partículas renderizadas.

## Fluxo e interações

1. O aluno escolhe uma experiência cadastrada, mede o pH inicial colocando a ponta do medidor no líquido e seleciona um indicador identificado.
2. Dosando por conta-gotas, compara pequenas adições. A bureta oferece volume maior com leitura graduada; ambos transferem volume real do modelo ao recipiente.
3. Com a sonda imersa, cada adição gera um ponto de medição. O aluno pode usar **Pausar** para examinar valor, cor e composição e **Continuar** para voltar a dosar.
4. A instrução inicial propõe atingir a faixa de pH de 6 a 8. O aluno explica por que o excesso de titulante ultrapassa essa faixa. **Reiniciar amostra** permite repetir com passos menores.

**Inverter ácido/base** troca a experiência. **Trocar indicador** alterna entre os dois indicadores e **Íons** abre a consulta de composição. A pipeta e a bureta controlam o volume. **Voltar ao Hub** fica entre as bancadas.

## Modelo e limites científicos

- Primeira versão: uma neutralização forte–forte com soluções de concentração conhecida para cálculo quantitativo; indicador com faixa de transição cadastrada. Outros casos só entram com modelo químico e dados próprios.
- O cálculo considera mols de ácido/base efetivamente adicionados, volume total e faixa de pH válida do caso. Definir temperatura de referência e hipóteses do modelo na implementação. Nunca converter diretamente a cor do indicador em um pH exato.
- O indicador apenas informa uma faixa; o medidor apresenta o valor numérico do modelo. Em caso de medidor fora do líquido, exibir “Fora da amostra”, não congelar um número sem contexto.
- Fora do primeiro escopo: ácidos fracos, tamponamento, misturas universais, atividade iônica, calibração real do eletrodo e segurança de laboratório físico. Todos os reagentes são virtuais. A [RSC usa mudanças de cor de indicadores](https://edu.rsc.org/experiments/testing-acids-and-bases-on-a-microscale/564.article) e [dosagem gradual para estudar neutralização](https://edu.rsc.org/experiments/neutralising-an-acidic-solution/1756.article).

## Percurso e aceite

Medir a amostra inicial, adicionar base em etapas, anotar a faixa de viragem, ultrapassar o alvo e repetir com doses menores. Aceite: volume transferido e eixo do gráfico concordam; leitura pH não depende do VFX; indicador e número têm semânticas distintas; reinício limpa mistura e série; leitura permanece compreensível sem depender só de cor; medidor e frascos são acessíveis por pega e raio XR. Validar matemática e ergonomia separadamente; nenhum build sem pedido.
