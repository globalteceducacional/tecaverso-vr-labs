# Short GDD — Soluções e pH

**Soluções e pH** reúne duas bancadas na mesma sala de Química. Os verbos são **preparar** e **medir**. O aluno pode preparar e diluir sais à esquerda e medir uma neutralização à direita. Cada bancada conserva seu próprio estado. Exploração individual offline, de 10 a 15 minutos por bancada.

## Protótipo e inventário de interação

As imagens abaixo são **propostas de interface** capturadas do [protótipo HTML interativo](prototypes/solucoes-ph/index.html). No navegador, os botões de dose e de transferência representam a mão do estudante. Em XR, a ponta do instrumento e a boca do recipiente determinam o destino.

![Visão das duas bancadas, dos instrumentos e dos leitores locais](../GeneratedMedia/GDD/solucoes-ph/entrada.png)
![Preparação em A, transferência para B e diluição com comparação das duas concentrações](../GeneratedMedia/GDD/solucoes-ph/preparo.png)
![Mensagem ao tentar misturar sais diferentes](../GeneratedMedia/GDD/solucoes-ph/recusa.png)
![Leitura de pH, série medida e pausa após ultrapassar a faixa](../GeneratedMedia/GDD/solucoes-ph/leitura.png)
![Confirmação local antes de descartar a medição](../GeneratedMedia/GDD/solucoes-ph/confirmacao.png)

| Elemento | Local e ação | Visibilidade |
|---|---|---|
| Dosador de água, duas colheres, béqueres A/B | Na bancada de preparo. Segure, aponte sobre a boca e acione o gatilho. Incline o béquer para transferir solução. | Presentes na entrada, rótulos nos apoios. |
| Leitor de preparo | Atrás de A/B, informa mL, massa total e dissolvida, g/L e depósito. Compara as amostras lado a lado. | Sempre, atualizado depois de cada operação. |
| Condições e observação | No leitor de preparo, alternar 20/40 °C, marcas e lupa qualitativa. A ajuda alterna entre preparar, comparar e diluir. | Marcas ligadas, lupa desligada na entrada. |
| Esvaziar A / B | No leitor, pede confirmação para o respectivo béquer. | Pergunta substitui os controles da bancada até confirmar ou cancelar. |
| Pipeta, bureta e sonda de pH | Na segunda bancada. Posicione a saída sobre a amostra ou mergulhe a ponta da sonda. | Presentes na entrada. |
| Leitor de pH e curva | Na bancada de medição. Concentração inicial, volume dosado, indicador, cor por extenso, pH e histórico por volume. | Visível simultaneamente com a mistura. Fora do líquido a sonda informa sua condição. |
| Condições de medição | No leitor de pH, trocar amostra, indicador, consultar espécies, pausar ou reiniciar. | Íons ocultos na entrada. Trocar ou reiniciar pede confirmação local. |
| Voltar ao Hub | No centro entre as bancadas. | Sempre, com confirmação de saída. |

Vidraria e instrumentos usam pega direta ou por raio e retornam ao apoio ao soltar. O foco segue a silhueta da ferramenta. A água e as soluções são incolores, com leve contraste no material para mostrar o menisco. O sedimento acompanha a massa em excesso; as gotas e as oscilações confirmam a ação. O agitador é a própria vidraria agarrável: movimente-a para observar a oscilação. A leitura de equilíbrio é imediata.

Para a bancada de preparo, considere o volume da água como aproximação do volume final e 1 g/mL para a água. A e B comportam 200 mL cada. Uma ação fornece até 25 mL de água, 5 g de um sal ou até 10 mL de solução decantada. O depósito permanece na origem. Por 100 mL de água, o KCl dissolve aproximadamente 34 g a 20 °C e 40 g a 40 °C. Para o NaCl usa-se 36 g arredondados nas duas posições. [Hofstra University, guia de solubilidade](https://www.hofstra.edu/pdf/academics/colleges/seas/ctl/misp/misp_solubility_unit_teacher_guidel1-3_jul11.pdf)

## Objetivo e pergunta

Como massa de soluto e volume de solução determinam a concentração? O aluno prepara, compara e dilui soluções, distinguindo material dissolvido de sólido que permanece no fundo.

## Sala e objetos

- Bancada aberta e circulável com béqueres graduados agarráveis, água, colheres dosadoras e área de comparação A/B. A estação identifica nome e capacidade de cada objeto. Mover o béquer agita o líquido.
- Cada frasco usa o sistema visual compartilhado: nível de enchimento, superfície que oscila ao ser movida e partículas de despejo. Grãos sólidos usam uma apresentação distinta. Uma lupa molecular fixa junto à área de comparação mostra a dispersão relativa das partículas.
- O leitor fixo reúne dados de A e B. Frascos vazios e cheios mantêm seus pontos de pega.

## Fluxo e interações

1. O aluno escolhe um dos dois sais e adiciona água e doses conhecidas ao béquer A. Ao mover o béquer, vê o líquido oscilar. O leitor mostra a massa dissolvida em equilíbrio na temperatura escolhida.
2. Prepara B com outra massa ou volume e aproxima os frascos para comparar concentrações. Rótulos locais mostram soluto, massa total adicionada, massa dissolvida, volume da solução e concentração.
3. Transfere uma porção de A para B e acrescenta solvente. O modelo conserva a quantidade de soluto efetivamente transferida e recalcula a concentração; o líquido não duplica ao passar entre frascos.
4. O controle de duas temperaturas no leitor alterna entre os dados tabelados a 20 e 40 °C. Compare como o KCl e o NaCl respondem ao aquecimento.

O botão **Orientação** percorre três instruções opcionais, **Preparar**, **Comparar** e **Diluir**. **Lupa** e **Marcas** alternam as respectivas visualizações. **Esvaziar A**, **Esvaziar B** e **Voltar ao Hub** pedem confirmação.

## Modelo, leitura e limites

- No caso simples, concentração em massa `C = m_soluto dissolvido / V_solução`, com unidade explícita, por exemplo g/L. Não confundir volume de solvente com volume final da solução quando os dados os distinguirem.
- Diluição: a massa de soluto dissolvido na porção transferida é conservada ao adicionar solvente, enquanto o volume final cresce. Mostrar os valores antes e depois.
- Saturação depende de dados tabelados por soluto e temperatura. Uma quantidade adicional pode permanecer sólida; não aumentar indefinidamente a concentração exibida.
- Cor do líquido é recurso de identificação visual, não medidor universal de concentração. A lupa molecular é qualitativa e não representa número real de partículas ou dinâmica molecular.

Primeiro escopo: poucos solutos e faixas de temperatura com dados definidos; sem mistura arbitrária de vários solutos, reação química, densidade real variável ou fluido computacional completo. O sistema de líquidos é compartilhado com [Reações](gdd-quimica-reacoes.md) e [pH](gdd-quimica-acidos-bases-ph.md), enquanto o modelo de concentração permanece próprio desta sala.

## Percurso e aceite

Preparar duas soluções de volumes iguais e massas diferentes; diluir uma porção; adicionar soluto até observar material não dissolvido. Aceite: conservação de volume/soluto nas transferências dentro da simplificação declarada; unidade e fórmula coerentes; saturação não excede o dado cadastrado; frascos não transbordam sem feedback; vista de partículas acompanha o estado calculado; interação e leitura verificadas em XR. Nenhum build sem pedido.
