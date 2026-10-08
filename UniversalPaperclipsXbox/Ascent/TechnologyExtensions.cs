using System;
using System.Linq;
namespace UniversalPaperclipsXbox.Ascent
{
 public static partial class TechnologyTree
 {
  static TechnologyNode[] AdditionalNodes()
  {
   // Parallel branches, not a fictional single chronology of all communications/media.
   const string data=@"sales|Customer relationships|Relations clients|Business|1||market
marketing|Market segmentation|Segmentation du marché|Business|2|sales|market
lean|Lean and Toyota flow|Flux lean et Toyota|Business|2|craft|flow
sixsigma|Six Sigma and statistical quality|Six Sigma et qualité statistique|Business|4|statistics,quality|quality
leed|Sustainable building design (LEED principles)|Bâtiment durable (principes LEED)|Business|3|project|sustainability
project|Project management|Gestion de projet|Business|1||construction
leadership|Leadership and supervision|Leadership et supervision|Business|1||morale
hr|Human resources and training|RH et formation|Business|2|leadership,education|morale
functional|Functional management|Organisation fonctionnelle|Business|2|leadership|organization
matrix|Matrix project organization|Organisation matricielle|Business|4|functional,project|organization
operations|Operations planning|Planification des opérations|Business|3|lean,project|flow
math|Industrial mathematics|Mathématiques industrielles|Science|1||research
statistics|Probability and statistics|Probabilités et statistiques|Science|2|math|quality
controltheory|Feedback control systems|Systèmes asservis|Science|3|math,dc|drive
it|Information systems|Systèmes d'information|Computing|3|transistors|software
sram|Static RAM caches|Caches SRAM|Computing|5|ic|compute
dram|Dynamic RAM systems|Mémoire DRAM|Computing|5|ic|compute
largeram|Large address spaces|Grands espaces mémoire|Computing|6|dram,cpp|compute
cpu|General-purpose CPUs|Processeurs généralistes|Computing|4|transistors,assemblycode|compute
multicore|Multicore CPUs|Processeurs multicœurs|Computing|6|cpu,cpp|compute
gpu|Parallel graphics processors|Processeurs graphiques parallèles|Computing|6|cpu,sram|compute
gddr|GDDR bandwidth|Bande passante GDDR|Computing|6|gpu,dram|compute
npu|Neural accelerators|Accélérateurs neuronaux|Computing|7|gpu,smalllm|compute
communications|Industrial communication theory|Communications industrielles|Networks|2|math|network
rs232|RS-232 point-to-point serial|Liaison série RS-232|Networks|3|communications,transistors|network
twistedpair|Twisted-pair balanced links|Liaisons à paires torsadées|Networks|3|communications|network
coax|Coaxial links|Liaisons coaxiales|Networks|3|communications|network
ethernet|Ethernet networking|Réseaux Ethernet|Networks|4|twistedpair,it|network
gigabit|Gigabit Ethernet|Ethernet gigabit|Networks|6|ethernet,ic|network
fiber|Optical fiber networks|Réseaux à fibre optique|Networks|6|ethernet,ic|network
photonics|Integrated photonics|Photonique intégrée|Networks|8|fiber,ic|research
magnetic|Magnetic storage|Stockage magnétique|Storage|3|transistors|software
floppy|Removable floppy media|Disquettes amovibles|Storage|3|magnetic|software
hdd|Hard disk drives|Disques durs|Storage|4|magnetic|software
optical|CD-ROM and optical media|CD-ROM et supports optiques|Storage|5|ic|software
flash|Flash memory|Mémoire flash|Storage|5|ic|software
usb|USB removable drives|Clés USB amovibles|Storage|5|flash,it|software
ssd|Solid-state storage|Disques SSD|Storage|6|flash,hdd|software
nvme|NVMe storage interfaces|Interfaces de stockage NVMe|Storage|7|ssd,multicore|software";
   return data.Split(new[]{'\n','\r'},StringSplitOptions.RemoveEmptyEntries).Select(line=>{var p=line.Split('|');return N(p[0],p[1],p[2],p[3],int.Parse(p[4]),p[5],p[6],"Fund research and commissioning instead of expansion. Specialist wages continue. See implemented effects in the development ledger.","Financez la recherche et la mise en service plutôt que l'expansion. Les salaires continuent. Voir les effets implantés dans le registre.");}).ToArray();
  }
 }
}
