from plan import *
import re
summary=['# Проверка сборок Siemens NX 2506','','В каждой папке открывайте корневой файл вместе с его деталями. Для других вариантов используйте новый сеанс NX. В таблице эскизы подсчитаны по уникальным деталям. Вхождения включают повторы.','','| Вариант | Сборка | Детали | Вхождения | Эскизы | Audit и файлы | Пересечения | Испытано эскизов на копиях |','|---|---|---:|---:|---:|---|---|---:|']
total=[0]*7
for n,ps in parts.items():
 d=root/f'{n:02}'
 folder=root.parent/f'Вариант {n}'
 asm=rows[n-1]['name']+'.prt'
 target=folder/asm
 amount=(d/'parts.txt').read_text(encoding='utf8').splitlines()
 log=d/'result.txt'
 s=log.read_text(encoding='utf-8-sig',errors='replace') if log.exists() else ''
 ok=s.rstrip().endswith('AUDIT_OK\nFILES_OK') and {f.name for f in folder.glob('*')}=={asm,*[p+'.prt' for p in ps]}
 def items(pref):return [a for a in s.splitlines() if a.startswith(pref)]
 sketches=set(items('STATUS '))
 if not sketches:sketches=set(re.findall(r'.*WellConstrained DOF=0',s))
 pairs=items('PAIR ')
 fail=[x[5:-2] for x in pairs if x.endswith(' 1')]
 hits=[]
 prototype=''
 tested=set()
 for line in s.splitlines():
  if line.startswith('EDIT '):prototype=line[5:]
  if line.startswith('TEST ') and line.endswith('changed=True'):
   hits.append(line)
   tested.add((prototype,line.split()[1]))
 res='Пройдены' if ok else 'Не подтверждены'
 collisions=', '.join(fail) or ('Нет' if len(pairs)==len(amount)*(len(amount)-1)//2 else 'Не проверены')
 if ok:
  total=[a+b for a,b in zip(total,[1,len(ps),len(amount),len(sketches),len(pairs),len(fail),len(tested)])]
 label=f'[Вариант {n}](../Вариант%20{n}/)'
 link=f'[{asm}](../Вариант%20{n}/'+asm.replace(' ','%20')+')'
 summary.append(f'|{label}|{link}|{len(ps)}|{len(amount)}|{len(sketches)}|{res}|{collisions}|{len(tested)} · [Примечания]({n:02}/notes.md)|')
 if not ok:print(n,res);continue
 note=d/'notes.md'
 txt=note.read_text(encoding='utf8').split('## Проверка после открытия')[0].strip()
 txt+='\n\n## Проверка после открытия\n\n'
 txt+=f'[Журнал](result.txt) · {s.splitlines()[0]}\n\n'
 txt+=f'Вхождения {len(amount)}, прототипы {len(ps)}, эскизы {len(sketches)}. Все WellConstrained, DOF=0. В сборке одна фиксированная база. Все связи Solved, R/T/IR/IT = 0/0/0/0. '+('Использованы штатные связи исходника.' if n==1 else 'Остальные компоненты жёстко связаны с базой через Bond. При изменении размеров посадки не пересчитываются автоматически.')+'\n\n'
 txt+='Ниже — измерения NX. BOX содержит минимальные и максимальные координаты X, Y, Z в мм. Данные по цилиндрам, конусам и их осям см. в строках FACE журнала.\n\n'
 txt+='\n'.join('- '+x for x in items('BOX '))+'\n\n'
 txt+='\n'.join('- '+x[5:-2]+' — '+{'1':'объёмное пересечение','2':'раздельно','3':'касание'}.get(x[-1],x[-1]) for x in pairs)+'\n\n'
 geo=d/'geometry.txt'
 if geo.exists():
  geo_text=geo.read_text(encoding='utf-8-sig')
  exact=[]
  name=''
  for line in geo_text.splitlines():
   if line.startswith('PART '):name=line[5:]
   if line.startswith('EXACTBOX '):
    dims=line.split()[4:7]
    exact.append(f'- {name} по осям детали · {' × '.join(dims)} мм')
   if line.startswith('WARNING '):exact.append('- Предупреждение NX · '+line[8:])
  txt+='### Габариты и проекции\n\n'+'\n'.join(exact)+'\n\n'
  if (d/'Виды.png').exists():txt+='[Проекции кромок по данным NX](Виды.png). Положения надписей размеров вынесены на отдельные листы проекций эскизов.\n\n'
 if items('GAP '):
  txt+='Расстояния между раздельными телами по минимуму NX.\n\n'+'\n'.join('- '+x[4:] for x in items('GAP '))+'\n\n'
 txt+='### История построения\n\n'
 seen=set()
 for block in s.split('\nComponent ')[1:]:
  name=block.splitlines()[0]
  if name in seen:continue
  seen.add(name)
  txt+='**'+name+'**\n\n'
  for line in block.splitlines():
   if line.startswith(('PROFILE=','LABEL=','THICKNESS=','FLANGES=','BEND_STATE=','AdvancedFlange')) or ' section curves=' in line:txt+='- '+line+'\n'
  txt+='\n'
 txt+='### Проверка изменения размеров на временных копиях\n\n'
 if items('EDIT '):
  txt+='V — объём тела до и после в мм³. В журнале DIM приведены имена ведущих размеров.\n\n'
  txt+='\n'.join('- '+x for x in s.splitlines() if x.startswith(('EDIT ','TEST ','UNVERIFIED','DIAMETER_UNVERIFIED','TEST_ERROR','REBUILD_ERROR')))+'\n\n'
 else:txt+='Не проведена.\n\n'
 txt+='Интерактивная проверка читаемости всех размеров и перетаскивания компонентов остаётся открытой. Результаты сопоставления переходов и других мелких элементов приведены в примечаниях.\n'
 note.write_text(txt,encoding='utf8')
summary.insert(2,f'Автоматическая проверка пройдена у {total[0]} из 27 сборок. В проверенных комплектах {total[1]} файлов деталей, {total[2]} вхождений и {total[3]} эскизов. Исследовано {total[4]} пар тел, из них {total[5]} с объёмным пересечением. Перестроение с изменением геометрии подтверждено у {total[6]} эскизов на копиях.\n')
summary+=['','## Ограничения','', 'Обычный крепёж, функциональный винт 3 варианта 11 и резьба исключены. Если отверстие или стержень заданы только обозначением М, использован номинальный диаметр. Принятые размеры и упрощения записаны в примечаниях каждого варианта. В новых сборках жёсткие связи Bond сохраняют взаимное положение. После изменения посадочных размеров проверьте положение повторно. Во всех вариантах интерактивная читаемость эскизов и соответствие каждого элемента чертежу требуют проверки.']
(root/'Результаты.md').write_text('\n'.join(summary),encoding='utf8')
print(total)
