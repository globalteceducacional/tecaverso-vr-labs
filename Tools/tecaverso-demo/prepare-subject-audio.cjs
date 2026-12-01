const fs=require('node:fs');
const cp=require('node:child_process');
const path=require('node:path');
const [subject,language]=process.argv.slice(2);
if(!['chemistry','biology'].includes(subject)||!['pt','en'].includes(language))throw Error('Usage: node prepare-subject-audio.cjs chemistry|biology pt|en');
const bin=path.join(__dirname,'node_modules/@remotion/compositor-win32-x64-msvc');
const data=JSON.parse(fs.readFileSync('subject-showcases.json','utf8'))[subject][language];
const lines=[data.intro,...data.labs.map(l=>l.speech),data.closing];
const start=i=>i===0?.4:i===7?84.4:6.4+(i-1)*13;
function run(tool,args){const p=cp.spawnSync(path.join(bin,tool+'.exe'),args,{encoding:'utf8'});if(p.status!==0)throw Error(p.stderr||`${tool} failed: ${p.status}`);return p.stdout;}
function read(file){const b=fs.readFileSync(file);let data;for(let o=12;o+8<=b.length;){let size=b.readUInt32LE(o+4);if(b.toString('ascii',o,o+4)==='data'){data=b.subarray(o+8,o+8+size);break;}o+=8+size+(size%2);}if(!data)throw Error('No PCM data: '+file);return data;}
function wav(data){const b=Buffer.alloc(44+data.length);b.write('RIFF');b.writeUInt32LE(b.length-8,4);b.write('WAVEfmt ',8);b.writeUInt32LE(16,16);b.writeUInt16LE(1,20);b.writeUInt16LE(2,22);b.writeUInt32LE(48000,24);b.writeUInt32LE(192000,28);b.writeUInt16LE(4,32);b.writeUInt16LE(16,34);b.write('data',36);b.writeUInt32LE(data.length,40);data.copy(b,44);return b;}
const total=90*48000,narration=Buffer.alloc(total*4),timings=[];
for(let i=0;i<lines.length;i++){
 const id=String(i+1).padStart(2,'0'),input=`public/voiceover/${subject}-${language}-source/${id}.mp3`,temp=`public/voiceover/${subject}-${language}-${id}.wav`;
 const duration=Number(run('ffprobe',['-v','error','-show_entries','format=duration','-of','csv=p=0',input]));
 const window=i===0||i===7?5.5:11;
 const speed=Math.max(1,duration/(window-.15));
 if(speed>1.12)throw Error(`Speech too long: ${subject} ${language} ${id}`);
 run('ffmpeg',['-v','error','-y','-i',input,'-af',`atempo=${speed},loudnorm=I=-18:TP=-3:LRA=7`,'-ar','48000','-ac','2','-c:a','pcm_s16le',temp]);
 const pcm=read(temp),actual=pcm.length/192000,s=start(i);
 if(s+actual>90)throw Error('Speech exceeds video');
 pcm.copy(narration,Math.round(s*48000)*4);
 timings.push({start:s,end:s+actual,text:lines[i]});
 console.log(`${subject} ${language} ${id}: ${actual.toFixed(2)}s`);
}
const ambient=read('public/audio/tecaverso-ambient.wav'),ducked=Buffer.alloc(total*4);
const smooth=x=>{x=Math.max(0,Math.min(1,x));return x*x*(3-2*x)};
for(let i=0;i<total;i++){
 const t=i/48000;let speech=0;
 for(const s of timings)speech=Math.max(speech,smooth((t-s.start+.35)/.35)*(1-smooth((t-s.end)/.65)));
 const gain=.65-(.65-.28)*speech;
 for(let ch=0;ch<2;ch++){const o=i*4+ch*2;ducked.writeInt16LE(Math.round(ambient.readInt16LE(o)*gain),o);}
}
fs.writeFileSync(`public/voiceover/${subject}-${language}-narration.wav`,wav(narration));
fs.writeFileSync(`public/audio/${subject}-${language}-ambient.wav`,wav(ducked));
fs.mkdirSync('out',{recursive:true});
const stamp=s=>{const ms=Math.round(s*1000),h=Math.floor(ms/3600000),m=Math.floor(ms%3600000/60000),ss=Math.floor(ms%60000/1000);return `${String(h).padStart(2,'0')}:${String(m).padStart(2,'0')}:${String(ss).padStart(2,'0')},${String(ms%1000).padStart(3,'0')}`;};
fs.writeFileSync(`out/Tecaverso-${subject}-${language}.srt`,timings.map((s,i)=>`${i+1}\n${stamp(s.start)} --> ${stamp(s.end)}\n${s.text}\n`).join('\n'));
