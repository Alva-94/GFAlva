import openpyxl
import os

excel_path = r'D:\STS2mod\GFAlva素材\资源表GFAlva.xlsx'
output_dir = r'D:\STS2mod\GFAlva\Scripts\Cards'

os.makedirs(output_dir, exist_ok=True)

wb = openpyxl.load_workbook(excel_path)
ws = wb['Cards']

seen_ids = set()
seen_numbers = set()
rows = []

for row in ws.iter_rows(min_row=2, values_only=True):
    number = row[0]
    card_id = row[2]
    
    if number is None or card_id is None:
        continue
    
    number_str = str(number).strip()
    card_id_str = str(card_id).strip()
    
    if not number_str or not card_id_str:
        continue
    
    if number_str in seen_numbers:
        continue
    if card_id_str in seen_ids:
        continue
    
    seen_numbers.add(number_str)
    seen_ids.add(card_id_str)
    rows.append((number_str, card_id_str))

# 预检查：收集所有目标文件名并检测冲突
target_files = []
conflicts = []
for number_str, card_id_str in rows:
    padded_number = number_str.zfill(2)
    filename = f'{padded_number}{card_id_str}.cs'
    filepath = os.path.join(output_dir, filename)
    target_files.append((filepath, card_id_str))
    if os.path.exists(filepath):
        conflicts.append(filename)

if conflicts:
    print(f'发现 {len(conflicts)} 个同名文件，已保留原文件，未生成任何新文件：')
    for name in conflicts:
        print(f'  - {name}')
    exit(0)

# 无冲突，执行生成
for filepath, card_id_str in target_files:
    content = f"""using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using GFAlva.Scripts.Patchs;
using GFAlva.Scripts.Powers;

namespace GFAlva.Scripts.Cards;

[Pool(typeof(GFAlvaCardPool))]
public class {card_id_str} : CustomCardModel
{{
    //基础信息
    public {card_id_str}() : base("", CardType, CardRarity, TargetType)
    {{
    }}

    //卡图路径
    public override string PortraitPath => $"res://GFAlva/images/cards/Beta.png";

    //卡牌标签
    protected override HashSet<CardTag> CanonicalTags =>[

    ];

    //卡牌关键词
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        
    ];

    //卡牌提示文本
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        
    ];

    //动态变量
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        
    ];

    //打出效果
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {{
        
    }}

    //升级效果
    protected override void OnUpgrade()
    {{
        
    }}
}}
"""
    with open(filepath, 'w', encoding='utf-8') as f:
        f.write(content)

print(f'Successfully generated {len(rows)} C# files in {output_dir}')
