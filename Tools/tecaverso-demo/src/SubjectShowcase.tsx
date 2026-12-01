import { Audio, Video } from "@remotion/media";
import { AbsoluteFill, Series, staticFile, useCurrentFrame, useVideoConfig } from "remotion";
import { LabFrame, base, videoStyle } from "./Design";
import content from "../subject-showcases.json";
import type { ReactNode } from "react";

type Subject = "chemistry" | "biology";
type Language = "pt" | "en";
const sceneStart = (index: number) => index === 0 ? 0 : index === 7 ? 84 : 6 + (index - 1) * 13;
const spokenDurations = {
  chemistry: { pt: [4.73, 7.83, 8.35, 7.35, 7.56, 7.18, 7.39, 5.11], en: [4.13, 7.56, 7.23, 7.11, 8.33, 6.53, 7.90, 5.21] },
  biology: { pt: [4.92, 7.49, 7.59, 7.23, 8.28, 7.68, 7.06, 5.33], en: [4.18, 6.96, 7.68, 6.36, 7.11, 6.19, 6.60, 5.26] },
};
const SpokenSubtitle = ({ subject, language }: { subject: Subject; language: Language }) => {
  const frame = useCurrentFrame();
  const { fps } = useVideoConfig();
  const time = frame / fps;
  const script = content[subject][language];
  const lines = [script.intro, ...script.labs.map((lab) => lab.speech), script.closing];
  const active = lines.findIndex((_, index) => time >= sceneStart(index) + 0.4 && time < sceneStart(index) + 0.4 + spokenDurations[subject][language][index]);
  if (active < 0) return null;
  return <div style={{ position: "absolute", bottom: 198, left: 180, right: 180, textAlign: "center", background: "rgba(2,23,50,.93)", padding: "14px 24px", borderRadius: 12, color: "white", fontSize: 30, fontWeight: 700, lineHeight: 1.25, textShadow: "0 2px 5px #000" }}>{lines[active]}</div>;
};
const Card = ({ children }: { children: ReactNode }) => <AbsoluteFill style={{ ...base, justifyContent: "center", padding: 112, boxSizing: "border-box" }}><div style={{ fontSize: 30, letterSpacing: 5, color: "#8AABFF" }}>TECAVERSO LABS</div>{children}</AbsoluteFill>;
export const SubjectShowcase = ({ subject, language }: { subject: Subject; language: Language }) => {
  const { fps } = useVideoConfig();
  const script = content[subject][language];
  const sources = content[subject].pt.labs;
  const mediaFolder = subject === "chemistry" ? "chemistry" : "biology";
  const header = language === "pt" ? `${script.name.toUpperCase()} EM REALIDADE VIRTUAL` : `${script.name.toUpperCase()} IN VIRTUAL REALITY`;
  return <AbsoluteFill style={base}>
    <Audio src={staticFile(`audio/${subject}-${language}-ambient.wav`)} volume={1} premountFor={fps} />
    <Audio src={staticFile(`voiceover/${subject}-${language}-narration.wav`)} volume={1} premountFor={fps} />
    <Series>
      <Series.Sequence durationInFrames={6 * fps} premountFor={fps}><Card><div style={{ fontSize: 100, fontWeight: 800, marginTop: 32 }}>{script.name}</div><div style={{ fontSize: 40, marginTop: 32, color: "#E8E6FE" }}>{language === "pt" ? "Seis laboratórios interativos" : "Six interactive virtual labs"}</div></Card></Series.Sequence>
      {script.labs.map((lab, index) => <Series.Sequence key={index} name={lab.title} durationInFrames={13 * fps} premountFor={fps}>
        <LabFrame number={String(index + 1).padStart(2, "0")} title={lab.title} description={lab.description} header={header}>
          <Video src={staticFile(`media/${mediaFolder}/${sources[index].file}`)} trimBefore={Math.round(sources[index].trim * fps)} durationInFrames={13 * fps} muted premountFor={fps} objectFit="contain" style={videoStyle} />
        </LabFrame>
      </Series.Sequence>)}
      <Series.Sequence durationInFrames={6 * fps} premountFor={fps}><Card><div style={{ fontSize: 88, fontWeight: 800, marginTop: 36 }}>{language === "pt" ? "Explore. Compare. Compreenda." : "Explore. Compare. Understand."}</div><div style={{ fontSize: 34, marginTop: 28, color: "#E8E6FE" }}>{language === "pt" ? `${script.name} interativa em realidade virtual` : `Interactive ${script.name.toLowerCase()} in virtual reality`}</div></Card></Series.Sequence>
    </Series>
    <SpokenSubtitle subject={subject} language={language} />
  </AbsoluteFill>;
};
